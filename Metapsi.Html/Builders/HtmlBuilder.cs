using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public interface IInlineImport : IHasDependencyRequirements, IProvidesDependencies
{
    void Import(HtmlBuilder b);
}

internal class RequiredDependenciesTracker
{
    private readonly List<IDependency> requiredDependencies = new List<IDependency>();

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies;

    public void Require(IDependency dependency)
    {
        if (!requiredDependencies.Contains(dependency))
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
    private readonly IJsonSerializer jsonSerializer;
    private readonly IHasher hasher;

    /// <summary>
    /// The HTML document
    /// </summary>
    public HtmlDocument Document { get; private set; }

    private HtmlBuilder(
        IResourcePathResolver resourceResolver,
        IJsonSerializer jsonSerializer,
        IHasher hasher,
        IDependencyResolver dependencyResolver)
    {
        this.Document = new HtmlDocument();
        this.ResourceResolver = resourceResolver;
        this.jsonSerializer = jsonSerializer;
        this.hasher = hasher;
        DependencyResolver = dependencyResolver;
    }

    public IResourcePathResolver ResourceResolver { get; private set; }
    public IDependencyResolver DependencyResolver { get; }

    public string ResolvePath(ResourceIdentifier resource)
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

    public static HtmlDocument FromDefault(
        IResourcePathResolver resourceResolver,
        IJsonSerializer jsonSerializer,
        IHasher hasher,
        IDependencyResolver dependencyResolver,
        Action<HtmlBuilder> build)
    {
        var b = new HtmlBuilder(resourceResolver, jsonSerializer, hasher, dependencyResolver);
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
        foreach (var topDependency in new List<IDependency>(b.requiredDependenciesTracker.RequiredDependencies))
        {
            ResolveDependency(b, dependencyResolver, topDependency, new HashSet<string>());
        }
        //ResolveDependencies(b, dependencyResolver, b.RequiredDependencies, new HashSet<string>());
        return b.Document;
    }


    private static void ResolveDependency(HtmlBuilder b, IDependencyResolver dependencyResolver, IDependency required, HashSet<string> resolvedDependencyIds)
    {
        // They're not compared to the ones that are already added
        // The're compared to the ones that are registered in the provider

        var import = dependencyResolver.GetImport(required);
        foreach(var transientResolved in import.ProvidedDependencies)
        {
            resolvedDependencyIds.Add(transientResolved.GetDependencyId(b.jsonSerializer, b.hasher));
        }
        foreach (var transientDependency in import.RequiredDependencies)
        {
            resolvedDependencyIds.Add(transientDependency.GetDependencyId(b.jsonSerializer, b.hasher));
            ResolveDependency(b, dependencyResolver, transientDependency, resolvedDependencyIds);
        }
        import.Import(b);

        //IReadOnlyList<IDependency> requiredDependenciesSnapshot = new List<IDependency>(requiredDependencies);

        //foreach (var dependency in required.re)
        //{
        //    // Already handled
        //    if (!resolvedDependencyIds.Add(dependency.GetDependencyId(b.jsonSerializer, b.hasher)))
        //    {
        //        continue;
        //    }

        //    if (resourceResolver.Repository.TryGetByDependencyId(dependency.GetDependencyId(b.jsonSerializer, b.hasher), out var resource))
        //    {
        //        // dependency resolved by registered resource, so reference that

        //        if (resource is IProvidesDependencies)
        //        {
        //            var dependencyProvider = resource as IProvidesDependencies;
        //            foreach (var resourceResolvedDependency in dependencyProvider.ProvidedDependencies)
        //            {
        //                resolvedDependencyIds.Add(resourceResolvedDependency.GetDependencyId(b.jsonSerializer, b.hasher));
        //            }
        //        }

        //        if (resource is IHasDependencyRequirements)
        //        {
        //            var requirements = resource as IHasDependencyRequirements;
        //            ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
        //        }

        //        if (resource is IInlineImport)
        //        {
        //            var inlineImport = resource as IInlineImport;
        //            inlineImport.Import(b);
        //        }
        //        else
        //        {
        //            throw new System.Exception($"Resource {resource.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
        //        }
        //    }
        //    else
        //    {
        //        if (dependency is IHasDependencyRequirements)
        //        {
        //            var requirements = dependency as IHasDependencyRequirements;
        //            ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
        //        }

        //        if (dependency is IInlineImport)
        //        {
        //            var inlineImport = dependency as IInlineImport;
        //            inlineImport.Import(b);
        //        }
        //        else
        //        {
        //            throw new System.Exception($"Dependency {dependency.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
        //        }
        //    }
        //}
    }

    //private static void ResolveDependencies(HtmlBuilder b, IDependencyResolver dependencyResolver, IReadOnlyList<IDependency> requiredDependencies, HashSet<string> resolvedDependencyIds)
    //{
    //    // They're not compared to the ones that are already added
    //    // The're compared to the ones that are registered in the provider

    //    IReadOnlyList<IDependency> requiredDependenciesSnapshot = new List<IDependency>(requiredDependencies);

    //    foreach (var dependency in requiredDependenciesSnapshot)
    //    {
    //        // Already handled
    //        if (!resolvedDependencyIds.Add(dependency.GetDependencyId(b.jsonSerializer, b.hasher)))
    //        {
    //            continue;
    //        }

    //        if (resourceResolver.Repository.TryGetByDependencyId(dependency.GetDependencyId(b.jsonSerializer, b.hasher), out var resource))
    //        {
    //            // dependency resolved by registered resource, so reference that

    //            if (resource is IProvidesDependencies)
    //            {
    //                var dependencyProvider = resource as IProvidesDependencies;
    //                foreach (var resourceResolvedDependency in dependencyProvider.ProvidedDependencies)
    //                {
    //                    resolvedDependencyIds.Add(resourceResolvedDependency.GetDependencyId(b.jsonSerializer, b.hasher));
    //                }
    //            }

    //            if (resource is IHasDependencyRequirements)
    //            {
    //                var requirements = resource as IHasDependencyRequirements;
    //                ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
    //            }

    //            if (resource is IInlineImport)
    //            {
    //                var inlineImport = resource as IInlineImport;
    //                inlineImport.Import(b);
    //            }
    //            else
    //            {
    //                throw new System.Exception($"Resource {resource.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
    //            }
    //        }
    //        else
    //        {
    //            if (dependency is IHasDependencyRequirements)
    //            {
    //                var requirements = dependency as IHasDependencyRequirements;
    //                ResolveDependencies(b, resourceResolver, requirements.RequiredDependencies, resolvedDependencyIds);
    //            }

    //            if (dependency is IInlineImport)
    //            {
    //                var inlineImport = dependency as IInlineImport;
    //                inlineImport.Import(b);
    //            }
    //            else
    //            {
    //                throw new System.Exception($"Dependency {dependency.GetType().Name} must implement {nameof(IInlineImport)} to be imported in the HtmlDocument");
    //            }
    //        }
    //    }
    //}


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

}