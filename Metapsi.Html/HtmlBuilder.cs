using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Xml.Linq;


namespace Metapsi.Html;


public class HtmlAttributes : Dictionary<string, string>
{

}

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
        foreach (var dependency in hasDependencyRequirements.RequiredDependencies)
        {
            canRequireDependency.Require(dependency);
        }
    }
}

public class ServerLayoutBuilder : ILayoutBuilder, ICanRequireDependency, IHasDependencyRequirements
{
    public readonly HtmlBuilder HtmlBuilder;

    public IReadOnlyList<IDependency> RequiredDependencies => HtmlBuilder.RequiredDependencies;

    public ServerLayoutBuilder(HtmlBuilder htmlBuilder)
    {
        this.HtmlBuilder = htmlBuilder;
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

    public Var<T> Const<T>(T value)
    {
        return new ServerVar<T>(value);
    }

    public Var<TResult> Get<TInput, TResult>(Var<TInput> input, Expression<Func<TInput, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input)));
    }

    public Var<TResult> Get<TInput1, TInput2, TResult>(Var<TInput1> input1, Var<TInput2> input2, Expression<Func<TInput1, TInput2, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Expression<Func<TInput1, TInput2, TInput3, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4), GetValue(input5)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Var<TInput6> input6, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4), GetValue(input5), GetValue(input6)));
    }

    public Var<bool> HasValue(Var<string> v)
    {
        return new ServerVar<bool>(!string.IsNullOrEmpty(GetValue(v)));
    }

    public Var<bool> HasObject<T>(Var<T> v)
    {
        return new ServerVar<bool>(GetValue(v) != null);
    }

    public Var<List<T>> List<T>(IEnumerable<Var<T>> items)
    {
        var list = items.Cast<ServerVar<T>>().Select(x => x.ServerSideValue).ToList();
        return new ServerVar<List<T>>(list);
    }

    public Var<IVNode> Text(Var<string> text)
    {
        return new ServerVar<IVNode>(new HtmlText(GetValue(text)));
    }

    public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<AttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        AttributesBuilder<TTag> attributesBuilder = new AttributesBuilder<TTag>(HtmlBuilder.ResourceResolver);
        if (setProps != null)
        {
            setProps(attributesBuilder);
        }

        HtmlBuilder.RequireAll(attributesBuilder);

        return new ServerVar<IVNode>(new HtmlTag(GetValue(tagName), attributesBuilder.Attributes, GetValue(children).Cast<IHtmlNode>()));
    }

    Var<IVNode> ILayoutBuilder.Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag<TTag>(tagName, setProps, children);
    }

    public Var<IVNode> Optional(Var<bool> ifValue, Func<ServerLayoutBuilder, Var<IVNode>> buildControl)
    {
        var isTrue = GetValue(ifValue);
        return isTrue ? buildControl(this) : this.Text(this.Const(string.Empty));
    }

    Var<IVNode> ILayoutBuilder.Optional(Var<bool> ifValue, Func<ILayoutBuilder, Var<IVNode>> buildControl)
    {
        return this.Optional(ifValue, buildControl);
    }

    public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<ServerLayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        var inputItems = GetValue(list);
        var transformedVars = inputItems.Select(input => transform(this, new ServerVar<TIn>(input))).ToList();
        var outputItems = transformedVars.Select(x => GetValue(x)).ToList();
        return new ServerVar<List<TOut>>(outputItems);
    }

    Var<List<TOut>> ILayoutBuilder.Map<TIn, TOut>(Var<List<TIn>> list, Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        return this.Map(list, transform);
    }

    public Var<TResult> If<TResult>(Var<bool> check, Func<ServerLayoutBuilder, Var<TResult>> ifTrue, Func<ServerLayoutBuilder, Var<TResult>> ifFalse)
    {
        var isTrue = GetValue(check);
        return isTrue ? ifTrue(this) : ifFalse(this);
    }

    Var<TResult> IIfExpressionBuilder<ILayoutBuilder>.If<TResult>(Var<bool> check, Func<ILayoutBuilder, Var<TResult>> ifTrue, Func<ILayoutBuilder, Var<TResult>> ifFalse)
    {
        return this.If(check, ifTrue, ifFalse);
    }

    public void Require(IDependency dependency)
    {
        this.HtmlBuilder.Require(dependency);
    }
}

public class ClientLayoutBuilder : LayoutBuilder
{
    public ClientLayoutBuilder(LayoutBuilder b) : base((b as ISyntaxBuilder).ModuleBuilder, (b as ISyntaxBuilder).GetNodes())
    {
    }

    public ClientLayoutBuilder(ModuleBuilder b, List<SyntaxNode> nodes) : base(b, nodes)
    {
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
        //this.DependencyResolver = new DependencyResolver(this);
        this.ResourceResolver = resourceResolver;
    }

    public IResourceResolver ResourceResolver { get; private set; }
    //public IDependencyResolver DependencyResolver { get; private set; }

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

    public IHtmlNode Text(string text)
    {
        return HtmlBuilderExtensions.Text(this, text);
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
    /// <summary>
    /// Adds children to head tag if they don't already exist
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nodes"></param>
    public static void HeadAppend(this HtmlBuilder b, params IHtmlNode[] nodes)
    {
        foreach (var node in nodes)
        {
            if (!b.Document.Head.Children.Any(x => x.IsEquivalentTo(node)))
            {
                b.Document.Head.AddChild(node);
            }
        }
    }

    /// <summary>
    /// Adds children to the body tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="nodes"></param>
    public static void BodyAppend(this HtmlBuilder b, params IHtmlNode[] nodes)
    {
        foreach (var node in nodes)
        {
            b.Document.Body.AddChild(node);
        }
    }


    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="attributes"></param>
    /// <param name="children"></param>
    /// <returns></returns>
    public static IHtmlNode Tag(this HtmlBuilder b, string tagName, IReadOnlyDictionary<string, string> attributes, List<IHtmlNode> children)
    {
        return new HtmlTag(tagName, attributes, children);
    }

    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="attributes"></param>
    /// <param name="children"></param>
    /// <returns></returns>
    public static IHtmlNode Tag(this HtmlBuilder b, string tagName, IReadOnlyDictionary<string, string> attributes, params IHtmlNode[] children)
    {
        return b.Tag(tagName, attributes, children.ToList());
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
        return b.Tag(tagName, children.ToList());
    }

    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="children"></param>
    /// <returns></returns>
    public static IHtmlNode Tag(this HtmlBuilder b, string tagName, List<IHtmlNode> children)
    {
        return b.Tag(tagName, new Dictionary<string, string>(), children);
    }

    public static IHtmlNode Tag<TTag>(this HtmlBuilder b, string tagName, Action<AttributesBuilder<TTag>> buildAttributes, List<IHtmlNode> children)
    {
        AttributesBuilder<TTag> builder = new(b.ResourceResolver);
        if (buildAttributes != null)
        {
            buildAttributes(builder);
        }
        foreach (var dependency in builder.RequiredDependencies)
        {
            b.Require(dependency);
        }
        return b.Tag(tagName, builder.Attributes, children);
    }

    public static IHtmlNode Tag<TTag>(this HtmlBuilder b, string tagName, Action<AttributesBuilder<TTag>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag(tagName, buildAttributes, children.ToList());
    }

    public static IHtmlNode Text(this HtmlBuilder b, string text)
    {
        return new HtmlText() { Text = text };
    }

    /// <summary>
    /// Adds <paramref name="src"/> script to document head if it doesn't already exist
    /// </summary>
    /// <param name="b"></param>
    /// <param name="src"></param>
    /// <param name="type"></param>
    public static void AddScript(this HtmlBuilder b, string src, string type = null)
    {
        b.HeadAppend(
            b.HtmlScript(
                b =>
                {
                    b.SetSrc(src);
                    if (!string.IsNullOrEmpty(type))
                    {
                        b.SetType(type);
                    }
                }));
    }

    public static void AddScript(this HtmlBuilder b, Assembly assembly, string jsFile, string type = null)
    {
        b.AddScript(jsFile, type);
    }

    public static void AddScriptModule(this HtmlBuilder b, string src)
    {
        b.AddScript(src, "module");
    }


    public static IHtmlNode Optional(this HtmlBuilder b, bool variable, Func<HtmlBuilder, IHtmlNode> ifTrue)
    {
        if (variable)
        {
            return ifTrue(b);
        }
        else return b.Text("");
    }
}