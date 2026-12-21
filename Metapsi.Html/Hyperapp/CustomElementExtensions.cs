using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;

namespace Metapsi.Html;

public interface ICustomElement : IDependency, IResourceContent
{
    string Tag { get; }
    Action<ModuleBuilder> BuildModule { get; }
}

/// <summary>
/// Keeps on-the-spot custom element definitions 
/// </summary>
public class CustomElement : ICustomElement
{
    public string Tag { get; }
    public Action<ModuleBuilder> BuildModule { get; }

    public string DependencyId => $"custom-element-{this.Tag}";

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var jsModuleFile = new JsModuleFile("custom-element", this.DependencyId);
        jsModuleFile.Add(moduleBuilder =>
        {
            this.BuildModule(moduleBuilder);
            var jsFragment = new JsFragment(this.DependencyId, moduleBuilder.Module, moduleBuilder.RequiredDependencies);
            return jsFragment;
        });

        return jsModuleFile.GetContent(resourcePathResolver, serializer, hasher, options);
    }

    public DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        this.BuildModule(moduleBuilder);
        var jsFragment = new JsFragment(this.DependencyId, moduleBuilder.Module, moduleBuilder.RequiredDependencies);
        return jsFragment.GetImport(b, dependencyResolver);
    }

    public CustomElement(string tag, Action<ModuleBuilder> buildModule)
    {
        this.Tag = tag;
        this.BuildModule = buildModule;
    }
}

public interface IHasInitProps<TProps>
{
    /// <summary>
    /// The initial object used to initialize a Hyperapp-based custom element
    /// </summary>
    public TProps props { get; set; }
}

public interface IRootControl
{
}

internal class RootControl : IRootControl
{
    public Var<IVNode> RootVirtualNode { get; set; }
}

public abstract class CustomElement<TModel> : ICustomElement
{
    public string Tag { get; protected set; }
    public Action<ModuleBuilder> BuildModule { get; }

    //private readonly Lazy<IReadOnlyList<IDependency>> requiredDependencies;

    //public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies.Value;

    //public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>() { this };

    public CustomElement()
    {
        this.BuildModule = this.BuildCustomElement;
        this.Tag = CustomElementExtensions.GetCustomElementTagName(this.GetType());
        this.DependencyId = $"custom-element-{this.Tag}";
        //this.requiredDependencies = new Lazy<IReadOnlyList<IDependency>>(() =>
        //{
        //    var moduleBuilder = new ModuleBuilder(IdentityResolver.Instance);
        //    this.BuildModule(moduleBuilder);
        //    return moduleBuilder.RequiredDependencies;
        //});
    }

    internal ClientLayoutBuilder rootLayoutBuilder { get; set; }
    /// <summary>
    /// could be different in case we use shadowDom
    /// </summary>
    internal Var<string> layoutRootTag { get; set; }

    public string DependencyId { get; }

    public abstract Var<HyperType.StateWithEffects> OnInit(SyntaxBuilder b, Var<Element> element);

    public abstract IRootControl OnRender(ClientLayoutBuilder b, Var<TModel> model);

    public virtual Var<Node> OnAttach(SyntaxBuilder b, Var<Element> element)
    {
        return element.As<Node>();
    }

    public virtual void OnCleanup(SyntaxBuilder b, Var<Element> element)
    {

    }

    public virtual void OnSubscribe(SyntaxBuilder b, Var<TModel> model, Var<List<HyperType.Subscription>> subscriptions)
    {
    }

    // style cannot be set on shadow root, so hide this one until I figure out how to do it better
    private IRootControl Root(Action<PropsBuilder<object>> setProps, params Var<IVNode>[] children)
    {
        return new RootControl() { RootVirtualNode = rootLayoutBuilder.Tag(this.layoutRootTag, setProps, children) };
    }

    public IRootControl Root(params Var<IVNode>[] children)
    {
        return Root(b => { }, children);
    }

    private void BuildCustomElement(ModuleBuilder b)
    {
        b.Call(b =>
        {
            b.DefineCustomElement(
                b.NewObj<HyperappCustomElementDefinition>(
                    b =>
                    {
                        b.Set(x => x.Tag, b.Const(this.Tag));
                        b.Set(x => x.Init, b.Def<SyntaxBuilder, Element, HyperType.StateWithEffects>(this.OnInit).As<Func<Element, HyperType.Init>>());
                        b.Set(x => x.View, b.Def((ClientLayoutBuilder b, Var<string> tagName, Var<TModel> model) =>
                        {
                            this.rootLayoutBuilder = b;
                            this.layoutRootTag = tagName;
                            return (this.OnRender(b, model) as RootControl).RootVirtualNode;
                        }).As<Func<string, object, IVNode>>());
                        b.Set(x => x.SubscribeFn, b.Def((SyntaxBuilder b, Var<TModel> model) =>
                        {
                            var subscriptions = b.NewCollection<HyperType.Subscription>();
                            this.OnSubscribe(b, model, subscriptions);
                            return subscriptions;
                        }).As<Func<object, List<HyperType.Subscription>>>());
                        b.Set(x => x.Attach, b.Def<SyntaxBuilder, Element, Node>(this.OnAttach));
                        b.Set(x => x.Cleanup, b.Def<SyntaxBuilder, Element>(this.OnCleanup));
                    }));
        });
    }


    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var jsModuleFile = new JsModuleFile("custom-element", this.DependencyId);
        jsModuleFile.Add(moduleBuilder =>
        {
            this.BuildModule(moduleBuilder);
            var jsFragment = new JsFragment(this.DependencyId, moduleBuilder.Module, moduleBuilder.RequiredDependencies);
            return jsFragment;
        });

        return jsModuleFile.GetContent(resourcePathResolver, serializer, hasher, options);
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        this.BuildModule(moduleBuilder);
        var jsFragment = new JsFragment(this.DependencyId, moduleBuilder.Module, moduleBuilder.RequiredDependencies);
        return jsFragment.GetImport(b, dependencyResolver);

        //var resolvingResource = dependencyResolver.GetResolvingResource(b.ResourcePathResolver, this);
        //if (resolvingResource != null)
        //{
        //    var path = b.ResolvePath(resolvingResource.ResourceIdentifier);
        //    var tag = b.HtmlScript(
        //        b =>
        //        {
        //            b.SetSrc(path);
        //        });
        //    return new Metapsi.DependencyImport(tag, resolvingResource.RequiredDependencies, resolvingResource.ProvidedDependencies);
        //}
        //else
        //{
        //    return new Metapsi.DependencyImport(
        //        b.HtmlScriptModule(
        //            b =>
        //            {
        //            },
        //            BuildModule),
        //        this.RequiredDependencies,
        //        this.ProvidedDependencies);
        //}
    }
}

public abstract class CustomElement<TModel, TProps> : CustomElement<TModel>, IHasInitProps<TProps>
{
    public TProps props { get; set; }

    public override Var<HyperType.StateWithEffects> OnInit(SyntaxBuilder b, Var<Element> element)
    {
        return OnInitProps(b, b.GetInitProps<TProps>(element));
    }
    public abstract Var<HyperType.StateWithEffects> OnInitProps(SyntaxBuilder b, Var<TProps> props);
}

public class ArcCustomElementDefinition
{
    public string Tag { get; set; }
    public Action<Element> Render { get; set; }
    public Action<Element> Attach { get; set; }
    public Action<Element> Cleanup { get; set; }
}

public static partial class CustomElementExtensions
{
    public static readonly ResourceIdentifier MetapsiCustomElementsJs = EmbeddedResource.Identifier(typeof(CustomElementExtensions).Assembly, ResourceIdentifier.DynamicVersion, "metapsi-custom-elements.js");

    /// <summary>
    /// Define a render/attach/cleanup custom element
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="render"></param>
    /// <param name="attach"></param>
    /// <param name="cleanup"></param>
    public static void DefineCustomElement(
        this SyntaxBuilder b,
        Var<string> tagName,
        Var<Action<Element>> render,
        Var<Action<Element>> attach,
        Var<Action<Element>> cleanup)
    {
        var metapsiCustomElementsJsResource = b.ResolvePath(MetapsiCustomElementsJs);
        var define = b.ImportName<Action<string, Action<Element>, Action<Element>, Action<Element>>>(metapsiCustomElementsJsResource, "defineRACCustomElement");
        b.Call(define, tagName, render, attach, cleanup);
    }

    public static void DefineCustomElement(
        SyntaxBuilder b,
        Var<ArcCustomElementDefinition> definition)
    {
        b.DefineCustomElement(
            b.Get(definition, x => x.Tag),
            b.Get(definition, x => x.Render),
            b.Get(definition, x => x.Attach),
            b.Get(definition, x => x.Cleanup));
    }

    /// <summary>
    /// Define a render/attach/cleanup custom element
    /// </summary>
    /// <param name="b"></param>
    /// <param name="tagName"></param>
    /// <param name="render"></param>
    /// <param name="attach"></param>
    /// <param name="cleanup"></param>
    public static void DefineCustomElement(
        this SyntaxBuilder b,
        string tagName,
        Action<SyntaxBuilder, Var<Element>> render,
        Action<SyntaxBuilder, Var<Element>> attach = null,
        Action<SyntaxBuilder, Var<Element>> cleanup = null)
    {
        if (attach == null) attach = (SyntaxBuilder b, Var<Element> node) => { };
        if (cleanup == null) cleanup = (SyntaxBuilder b, Var<Element> node) => { };

        var jsRender = b.Def("render", render);
        var jsAttach = b.Def("attach", attach);
        var jsCleanup = b.Def("cleanup", cleanup);
        b.DefineCustomElement(b.Const(tagName), jsRender, jsAttach, jsCleanup);
    }

    public static IHtmlNode HtmlCustomElement(
        this HtmlBuilder b,
        string tagName,
        Action<SyntaxBuilder, Var<Element>> render,
        Action<SyntaxBuilder, Var<Element>> attach = null,
        Action<SyntaxBuilder, Var<Element>> cleanup = null)
    {
        return b.HtmlScriptModule(
            b => b.Call(
                b => b.DefineCustomElement(tagName, render, attach, cleanup)));
    }

    public static void AddCustomElement(
        this HtmlBuilder b,
        string tagName,
        Action<SyntaxBuilder, Var<Element>> render,
        Action<SyntaxBuilder, Var<Element>> attach = null,
        Action<SyntaxBuilder, Var<Element>> cleanup = null)
    {
        b.HeadAppend(b.HtmlCustomElement(tagName, render, attach, cleanup));
    }

    public static void SetInitProps<TCustomElement, TModel, TInitProps>(this PropsBuilder<TCustomElement> b, Action<PropsBuilder<TInitProps>> setInitProps)
        where TCustomElement : CustomElement<TModel, TInitProps>, IHasInitProps<TInitProps>
        where TInitProps : new()
    {
        b.SetProps<IHasInitProps<TInitProps>>(
            b.NewObj(),
            b =>
            {
                b.Set(x => x.props, b.NewObj<TInitProps>(setInitProps));
            });
    }

    /// <summary>
    /// Retrieves the 'props' property of element as T
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="b"></param>
    /// <param name="e"></param>
    /// <returns></returns>
    public static Var<T> GetInitProps<T>(this SyntaxBuilder b, Var<Element> e)
    {
        var initProps = b.GetProperty<T>(e, "props");
        return initProps;
    }

    public static T RequireCustomElement<T>(this ICanRequireDependency b)
        where T : ICustomElement, new()
    {
        var customElement = new T();
        b.TrackWebComponent(customElement.Tag);
        b.Require(customElement);
        //b.Require(new JsFragment(customElement.DependencyId, customElement.BuildModule));
        return customElement;
    }
}
