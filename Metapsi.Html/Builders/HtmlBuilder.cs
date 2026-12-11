using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace Metapsi.Html;

public interface IInlineImport
{
    void Import(HtmlBuilder b);
}

internal class RequiredDependenciesTracker
{
    private readonly List<IDependency> requiredDependencies = new List<IDependency>();

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies;

    public void Require(IDependency dependency)
    {
        if (!requiredDependencies.Any(x => x.DependencyId == dependency.DependencyId))
        {
            this.requiredDependencies.Add(dependency);
        }
    }
}

internal static class RequiredDependenciesExtension
{
    public static void RequireAll(this ICanRequireDependency canRequireDependency, IHasDependencyRequirements hasDependencyRequirements)
    {
        if (hasDependencyRequirements == null)
            return;

        foreach (var dependency in hasDependencyRequirements.RequiredDependencies)
        {
            canRequireDependency.Require(dependency);
        }
    }
}

/// <summary>
/// Builder for an HTML document
/// </summary>
public class HtmlBuilder : ICanRequestResourcePath, ICanRequireDependency, IHasDependencyRequirements
{
    private readonly RequiredDependenciesTracker requiredDependenciesTracker = new RequiredDependenciesTracker();

    /// <summary>
    /// The HTML document
    /// </summary>
    public HtmlDocument Document { get; private set; }

    private HtmlBuilder(IResourceResolver resourceResolver)
    {
        this.Document = new HtmlDocument();
        this.ResourceResolver = resourceResolver;
    }

    public IResourceResolver ResourceResolver { get; private set; }

    public string ResolvePath(IResource resource)
    {
        return ResourceResolver.ResolvePath(resource);
    }

    /// <summary>
    /// Ensures that some dependency fragment exists in the final document
    /// </summary>
    /// <param name="dependency"></param>
    public void Require(IDependency dependency)
    {
        this.requiredDependenciesTracker.Require(dependency);
    }

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependenciesTracker.RequiredDependencies;

    /// <summary>
    /// Adds children to head tag if they don't already exist
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nodes"></param>
    public void HeadAppend(params IHtmlNode[] nodes)
    {
        foreach (var node in nodes)
        {
            if (!this.Document.Head.Children.Any(x => x.IsEquivalentTo(node)))
            {
                this.Document.Head.AddChild(node);
            }
        }
    }

    /// <summary>
    /// Adds children to the body tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nodes"></param>
    public void BodyAppend(params IHtmlNode[] nodes)
    {
        foreach (var node in nodes)
        {
            this.Document.Body.AddChild(node);
        }
    }

    public static HtmlDocument FromDefault(IResourceResolver resourceResolver, Action<HtmlBuilder> build)
    {
        var b = new HtmlBuilder(resourceResolver);
        b.HeadAppend(
            b.HtmlMeta(
                b =>
                {
                    b.SetAttribute("name", "viewport");
                    b.SetAttribute("content", "width=device-width, initial-scale=1");
                }),
            b.HtmlMeta(
                b =>
                {
                    b.SetAttribute("charset", "UTF-8");
                }));
        build(b);
        ResolveDependencies(b, b.ResourceResolver, b.RequiredDependencies, new HashSet<string>());
        return b.Document;
    }

    private static void ResolveDependencies(HtmlBuilder b, IResourceResolver resourceResolver, IReadOnlyList<IDependency> requiredDependencies, HashSet<string> resolvedDependencyIds)
    {
        // They're not compared to the ones that are already added
        // The're compared to the ones that are registered in the provider

        IReadOnlyList<IDependency> requiredDependenciesSnapshot = new List<IDependency>(requiredDependencies);

        foreach (var dependency in requiredDependenciesSnapshot)
        {
            // Already handled
            if (!resolvedDependencyIds.Add(dependency.DependencyId))
            {
                continue;
            }

            if (resourceResolver.Repository.TryGetByDependencyId(dependency.DependencyId, out var resource))
            {
                // dependency resolved by registered resource, so reference that

                if (resource is IProvidesDependencies)
                {
                    var dependencyProvider = resource as IProvidesDependencies;
                    foreach (var resourceResolvedDependency in dependencyProvider.ProvidedDependencies)
                    {
                        resolvedDependencyIds.Add(resourceResolvedDependency.DependencyId);
                    }
                }

                if (resource is IHasDependencyRequirements)
                {
                    var requirements = resource as IHasDependencyRequirements;
                    ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
                }

                if (resource is IInlineImport)
                {
                    var inlineImport = resource as IInlineImport;
                    inlineImport.Import(b);
                }
                else
                {
                    throw new System.Exception($"Resource {resource.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
                }
            }
            else
            {
                if (dependency is IHasDependencyRequirements)
                {
                    var requirements = dependency as IHasDependencyRequirements;
                    ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
                }

                if (dependency is IInlineImport)
                {
                    var inlineImport = dependency as IInlineImport;
                    inlineImport.Import(b);
                }
                else
                {
                    throw new System.Exception($"Dependency {dependency.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
                }
            }
        }
    }

    /// <summary>
    /// Adds the returned node to the body
    /// Sets:
    /// <para>&lt;html lang="en-US" dir="ltr"/&gt; </para>
    /// <para>&lt;meta name="charset" content="UTF-8" /&gt;</para>
    /// <para>&lt;meta name="viewport" content="width=device-width, initial-scale=1" /&gt;</para>
    /// </summary>
    /// <param name="build"></param>
    /// <returns></returns>
    public static HtmlDocument FromDefault(IResourceResolver resourceResolver, Func<HtmlBuilder, IHtmlNode> build)
    {
        return FromDefault(resourceResolver, b =>
        {
            b.BodyAppend(build(b));
        });
    }

    public void AddAttributes(HtmlTag existingTag, Action<AttributesBuilder> add)
    {
        var attributesBuilder = new AttributesBuilder(this.ResourceResolver);
        if (add != null)
        {
            add(attributesBuilder);
        }
        this.RequireAll(attributesBuilder);
        foreach (var attribute in attributesBuilder.Attributes)
        {
            existingTag.AddAttribute(attribute.Key, attribute.Value);
        }
    }

    public IHtmlNode Tag<TTag>(string tagName, Action<AttributesBuilder<TTag>> buildAttributes, IEnumerable<IHtmlNode> children)
    {
        AttributesBuilder<TTag> attributesBuilder = new(this.ResourceResolver);
        if (buildAttributes != null)
        {
            buildAttributes(attributesBuilder);
        }
        foreach (var dependency in attributesBuilder.RequiredDependencies)
        {
            this.Require(dependency);
        }

        return new HtmlTag(tagName, attributesBuilder.Attributes, children);
    }

    public IHtmlNode Text(string text)
    {
        return new HtmlText(text);
    }

    public IHtmlNode Layout(Func<ServerLayoutBuilder, Var<IVNode>> build)
    {
        var serverBuilder = new ServerLayoutBuilder(this);
        var nodeVar = build(serverBuilder);
        IHtmlNode resultNode = GetValue(nodeVar) as IHtmlNode;
        if (resultNode == null)
        {
            throw new System.Exception("Layout does not return a valid node");
        }

        return resultNode;
    }

    private T GetValue<T>(Var<T> fromVariable)
    {
        ServerVar<T> serverVariable = fromVariable as ServerVar<T>;
        if (serverVariable == null)
        {
            throw new Exception($"{this.GetType().Name} can only work with {typeof(ServerVar<>).Name}");
        }

        return serverVariable.ServerSideValue;
    }
}

public static class HtmlBuilderExtensions
{
    // 3 parameters

    public static IHtmlNode Tag<TTag>(this HtmlBuilder b, string tagName, Action<AttributesBuilder<TTag>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag(tagName, buildAttributes, children.ToList());
    }

    // 2 parameters

    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="children"></param>
    /// <returns></returns>
    public static IHtmlNode Tag(this HtmlBuilder b, string tagName, List<IHtmlNode> children)
    {
        return b.Tag<object>(tagName, b => { }, children);
    }

    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="children"></param>
    /// <returns></returns>
    public static IHtmlNode Tag(this HtmlBuilder b, string tagName, params IHtmlNode[] children)
    {
        return b.Tag<object>(tagName, b => { }, children.ToList());
    }


    ///// <summary>
    ///// Adds <paramref name="src"/> script to document head if it doesn't already exist
    ///// </summary>
    ///// <param name="b"></param>
    ///// <param name="src"></param>
    ///// <param name="type"></param>
    //public static void AddScript(this HtmlBuilder b, string src, string type = null)
    //{
    //    b.HeadAppend(
    //        b.HtmlScript(
    //            b =>
    //            {
    //                b.SetSrc(src);
    //                if (!string.IsNullOrEmpty(type))
    //                {
    //                    b.SetType(type);
    //                }
    //            }));
    //}

    //public static void AddScript(this HtmlBuilder b, Assembly assembly, string jsFile, string type = null)
    //{
    //    b.AddScript(jsFile, type);
    //}

    //public static void AddScriptModule(this HtmlBuilder b, string src)
    //{
    //    b.AddScript(src, "module");
    //}

    //public static IHtmlNode Optional(this HtmlBuilder b, bool variable, Func<HtmlBuilder, IHtmlNode> ifTrue)
    //{
    //    if (variable)
    //    {
    //        return ifTrue(b);
    //    }
    //    else return b.Text("");
    //}
}