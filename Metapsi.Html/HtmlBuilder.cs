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




public class ResolverOverride
{
    public string resolvedPath { get; private set; }

    public void ResolveTo(string redirectPath)
    {
        resolvedPath = redirectPath;
    }
}

//public class ResourceResolver : IResourcePathResolver
//{
//    // ResourceId -> Web path
//    public Dictionary<string, string> KnownResourcePaths { get; set; } = new Dictionary<string, string>();

//    public IResource GetDependencyResolver(string dependencyId)
//    {
//        return null;
//    }

//    public string ResolvePath(IResource resource)
//    {
//        if (KnownResourcePaths.TryGetValue(resource.FileName, out var path))
//        {
//            return path;
//        }

//        return string.Empty;
//    }
//}

//public class JsOnlyDependencyResolver : IDependencies
//{
//    //public void Import(IDependency dependency)
//    //{
//    //    // 
//    //}

//    public void Add(IDependency dependency)
//    {
        
//    }

//    public static readonly JsOnlyDependencyResolver Default = new JsOnlyDependencyResolver();

//    IReadOnlyList<IDependency> IDependencies.Dependencies => throw new NotImplementedException();
//}

//public class DependencyResolver : IDependencyResolver
//{
//    public DependencyResolver(HtmlBuilder htmlBuilder)
//    {
//        this.HtmlBuilder = htmlBuilder;
//    }

//    HtmlBuilder HtmlBuilder { get; set; }

//    HashSet<string> ResolvedIds = new HashSet<string>();

//    public void Import(IDependency dependency)
//    {
//        if (ResolvedIds.Contains(dependency.DependencyId))
//            return;

//        if (dependency is IDependencyDefaultImport)
//        {
//            IDependencyDefaultImport defaultImport = dependency as IDependencyDefaultImport;
//            defaultImport.Import(this.HtmlBuilder);
//            ResolvedIds.Add(dependency.DependencyId);
//            return;
//        }

//        throw new System.Exception($"Dependency {dependency.DependencyId} cannot be imported");
//    }
//}

///// <summary>
///// When resolving inside HTML, required tags are actually added to the document
///// </summary>
//public class InPageResolver : IResourceResolver
//{
//    private readonly HtmlBuilder htmlBuilder;

//    public InPageResolver(HtmlBuilder b)
//    {
//        this.htmlBuilder = b;
//    }

//    public Action<ResolverOverride, IResource> OverridePath = (b, resource) =>
//    {

//    };

//    HashSet<string> ResolvedDependencyIds = new HashSet<string>();
//    Dictionary<string, string> ResolvedPaths = new Dictionary<string, string>();

//    // Resolves a path. Could be for js or css or img src or anything
//    public string ResolvePath(IResource resource)
//    {
//        var resourceId = resource.ResourceId;
//        ResolvedPaths.TryGetValue(resourceId, out var path);
//        if (!string.IsNullOrEmpty(path))
//            return path;

//        // Enable overrides here

//        if (this.OverridePath != null)
//        {
//            var resolverOverride = new ResolverOverride();
//            this.OverridePath(resolverOverride, resource);
//            if (!string.IsNullOrEmpty(resolverOverride.resolvedPath))
//            {
//                ResolvedPaths[resourceId] = resolverOverride.resolvedPath;
//                return resolverOverride.resolvedPath;
//            }
//        }

//        var withDefaultResolver = resource as IResourceDefaultPath;
//        if (withDefaultResolver != null)
//        {
//            path = withDefaultResolver.GetDefaultPath();
//            ResolvedPaths[resourceId] = path;
//            return path;
//        }
//        else
//        {
//            return string.Empty;
//        }
//    }

//    // Ensures that some resource exists, for example CSS stylesheet, JavaScript module, CSS class
//    public void Import(IDependency dependency)
//    {
//        var dependencyId = dependency.DependencyId;
//        if (ResolvedDependencyIds.Contains(dependencyId))
//            return;

//        // Track as resolved before actually importing it
//        // This keeps recursive imports from going into infinite loop
//        ResolvedDependencyIds.Add(dependencyId);

//        // Enabled overrides here

//        var withDefaultResolver = dependency as IDependencyDefaultImport;
//        if (withDefaultResolver != null)
//        {
//            withDefaultResolver.Import(this.htmlBuilder);
//            //ResolvedDependencyIds.Add(dependencyId);
//        }
//    }
//}

public interface IInlineImport
{
    Action<HtmlBuilder> Import();
}

//public class DependenciesTracker : IDependencies
//{
//    internal List<IDependency> Dependencies { get; } = new List<IDependency>();

//    IReadOnlyList<IDependency> IDependencies.Dependencies => this.Dependencies;

//    public void Add(IDependency dependency)
//    {
//        if (!this.Dependencies.Any(x => x.DependencyId == dependency.DependencyId))
//        {
//            this.Dependencies.Add(dependency);
//        }
//    }
//}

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

/// <summary>
/// Builder for an HTML document
/// </summary>
public class HtmlBuilder : ICanRequestResourcePath, ICanRequireDependency, IHasDependencyRequirements, ILayoutBuilder<HtmlBuilder>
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
                    var importAction = inlineImport.Import();
                    importAction(b);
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
                    var importAction = inlineImport.Import();
                    importAction(b);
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

    ///// <summary>
    ///// Builds a fragment of a document, discarding the head and body
    ///// </summary>
    ///// <param name="build"></param>
    ///// <returns></returns>
    //public static IHtmlNode Node(
    //    IResourceResolver resourceResolver, 
    //    Func<HtmlBuilder, IHtmlNode> build)
    //{
    //    var builder = new HtmlBuilder(resourceResolver);
    //    return build(builder);
    //}

    //public IHtmlNode Tag(string tagName, IHtmlProps attrs, params IHtmlNode[] children)
    //{
    //    Dictionary<string, string> serverSideAttributes = attrs as Dictionary<string, string>;

    //    return HtmlBuilderExtensions.Tag(this, tagName, serverSideAttributes, children);
    //}

    public IHtmlNode Text(string text)
    {
        return HtmlBuilderExtensions.Text(this, text);
    }

    //public IHtmlPropsBuilder<TElement> GetPropsBuilder<TElement>()
    //{
    //    return new AttributesBuilder<TElement>(this.DependencyResolver, this.ResourceResolver);
    //}

    private T GetValue<T>(Var<T> fromVariable)
    {
        ServerVar<T> serverVariable = fromVariable as ServerVar<T>;
        if(serverVariable == null)
        {
            throw new Exception($"{nameof(HtmlBuilder)} can only work with {typeof(ServerVar<>).Name}");
        }

        return serverVariable.ServerSideValue;
    }

    Var<IVNode> ILayoutBuilder<HtmlBuilder>.Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag<TTag>(tagName, (AttributesBuilder<TTag> b) => setProps(b), children);
    }

    public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<AttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        AttributesBuilder<TTag> attributesBuilder = new AttributesBuilder<TTag>(this.ResourceResolver);
        if (setProps != null)
        {
            setProps(attributesBuilder);
        }

        this.RequireAll(attributesBuilder);

        return new ServerVar<IVNode>(new HtmlTag(GetValue(tagName), attributesBuilder.Attributes, GetValue(children).Cast<IHtmlNode>()));
    }

    public Var<IVNode> Text(Var<string> text)
    {
        return new ServerVar<IVNode>(new HtmlText(GetValue(text)));
    }

    public Var<IVNode> Optional(Var<bool> ifValue, Func<HtmlBuilder, Var<IVNode>> buildControl)
    {
        var isTrue = GetValue(ifValue);
        return isTrue ? buildControl(this) : this.Text(this.Const(string.Empty));
    }

    public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<HtmlBuilder, Var<TIn>, Var<TOut>> transform)
    {
        var inputItems = GetValue(list);
        var transformedVars = inputItems.Select(input => transform(this, new ServerVar<TIn>(input))).ToList();
        var outputItems = transformedVars.Select(x => GetValue(x)).ToList();
        return new ServerVar<List<TOut>>(outputItems);
    }

    public Var<T> Const<T>(T value)
    {
        return new ServerVar<T>(value);
    }

    public Var<List<T>> List<T>(IEnumerable<Var<T>> items)
    {
        var list = items.Cast<ServerVar<T>>().Select(x => x.ServerSideValue).ToList();
        return new ServerVar<List<T>>(list);
    }

    public Var<TResult> If<TResult>(Var<bool> check, Func<HtmlBuilder, Var<TResult>> ifTrue, Func<HtmlBuilder, Var<TResult>> ifFalse)
    {
        var isTrue = GetValue(check);
        return isTrue ? ifTrue(this) : ifFalse(this);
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

    //public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
    //{
    //    AttributesBuilder<TTag> attributesBuilder = new AttributesBuilder<TTag>(this.DependencyResolver, this.ResourceResolver);
    //    if (setProps != null)
    //    {
    //        setProps(attributesBuilder);
    //    }

    //    return new ServerVar<IVNode>(new HtmlTag(GetValue(tagName), attributesBuilder.Attributes, GetValue(children).Cast<IHtmlNode>()));
    //}

    //public Var<IVNode> Text(Var<string> text)
    //{
    //    return new ServerVar<IVNode>(new HtmlText(GetValue(text)));
    //}

    //public Var<T> Const<T>(T value)
    //{
    //    return new ServerVar<T>(value);
    //}

    //public Var<TResult> Get<TInput, TResult>(Var<TInput> input, Expression<Func<TInput, TResult>> expression)
    //{
    //    return new ServerVar<TResult>(expression.Compile()(GetValue(input)));
    //}

    //public Var<List<T>> ToList<T>(IEnumerable<Var<T>> items)
    //{
    //    var list = items.Cast<ServerVar<T>>().Select(x => x.ServerSideValue).ToList();
    //    return new ServerVar<List<T>>(list);
    //}

    //public Var<string> AsString<T>(Var<T> value)
    //{
    //    return new ServerVar<string>(GetValue(value).ToString());
    //}

    //public Var<IVNode> Optional(Var<bool> ifValue, Func<ILayoutBuilder, Var<IVNode>> buildControl)
    //{
    //    var isTrue = GetValue(ifValue);
    //    return isTrue ? buildControl(this) : this.Text(this.Const(string.Empty));
    //}

    //public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform)
    //{
    //    var inputItems = GetValue(list);
    //    var transformedVars = inputItems.Select(input => transform(this, new ServerVar<TIn>(input))).ToList();
    //    var outputItems = transformedVars.Select(x => GetValue(x)).ToList();
    //    return new ServerVar<List<TOut>>(outputItems);
    //}

    //public Var<List<T>> List<T>(params Var<T>[] values)
    //{
    //    return new ServerVar<List<T>>(values.Select(x => GetValue(x)).ToList());
    //}

    //public Var<TResult> If<TResult>(Var<bool> check, Func<ILayoutBuilder, Var<TResult>> ifTrue, Func<ILayoutBuilder, Var<TResult>> ifFalse)
    //{
    //    var isTrue = GetValue(check);
    //    return isTrue ? ifTrue(this) : ifFalse(this);
    //}

    //public Var<TResult> Switch<TResult, TInput>(Var<TInput> v, Func<ILayoutBuilder, Var<TResult>> @default, params (TInput, Func<ILayoutBuilder, Var<TResult>>)[] cases)
    //{
    //    var value = GetValue(v);
    //    throw new NotImplementedException();
    //}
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