using System;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

namespace Metapsi.Html;

public class JsFragment : IDependency, IInlineImport, IHasDependencyRequirements
{
    public string DependencyId { get; }
    public Action<ModuleBuilder> Builder { get; }

    private readonly Lazy<IReadOnlyList<IDependency>> requiredDependencies;

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies.Value;

    public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>() { this };

    public JsFragment(string dependencyId, Action<ModuleBuilder> build)
    {
        this.DependencyId = dependencyId;
        this.Builder = build;
        this.requiredDependencies = new Lazy<IReadOnlyList<IDependency>>(() =>
        {
            var moduleBuilder = new ModuleBuilder(IdentityResolver.Instance);
            this.Builder(moduleBuilder);
            return moduleBuilder.RequiredDependencies;
        });
    }

    void IInlineImport.Import(HtmlBuilder b)
    {
        b.HeadAppend(b.HtmlScriptModule(this.Builder));
    }

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        return this.DependencyId;
    }
}

public class JsModuleFile : IResourceContent, IInlineImport, IHasDependencyRequirements, IProvidesDependencies
{
    public JsModuleFile(string package, string moduleName)
    {
        this.Package = package;
        this.ModuleName = moduleName;
        //this.BuildModule = buildModule;
        var lowercaseName = this.ModuleName.ToLowerInvariant();
        if (!lowercaseName.EndsWith(".js"))
        {
            lowercaseName += ".js";
        }
        this.FileName = lowercaseName;
    }

    public string ModuleName { get; }

    public List<JsFragment> Fragments { get; } = new List<JsFragment>();

    public string FileName { get; }

    public string ResourceId => FileName;

    public IReadOnlyList<IDependency> RequiredDependencies => this.Fragments.SelectMany(x => x.RequiredDependencies).ToList();
    public IReadOnlyList<IDependency> ProvidedDependencies => Fragments;

    public string Package { get; }


    public JsModuleFile Add(JsFragment jsFragment)
    {
        if (!Fragments.Any(x => x.DependencyId == jsFragment.DependencyId))
        {
            this.Fragments.Add(jsFragment);
        }

        return this;
    }

    public string GetVersion(IResourcePathResolver resourceResolver, IJsonSerializer serializer, IHasher hasher)
    {
        var content = ToJs(resourceResolver, serializer, new ToJavaScriptOptions());
        return hasher.Hash(content);
    }

    public void Import(HtmlBuilder b)
    {
        var scriptPath = b.ResolvePath(new ResourceIdentifier(this.Package, ResourceIdentifier.DynamicVersion, this.FileName));
        b.HeadAppend(
            b.HtmlScript(
                b =>
                {
                    b.SetTypeModule();
                    b.SetSrc(scriptPath);
                }));
    }

    public string ToJs(IResourcePathResolver resourceResolver, Metapsi.IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        var module = ModuleBuilder.New(resourceResolver, b =>
        {
            foreach (var fragment in Fragments)
            {
                fragment.Builder(b);
            }
        });
        var content = module.ToJs(jsonSerializer, options);
        return content;
    }

    public async Task WriteAsync(Stream stream, ResourceBuilderOptions options)
    {
        var content = this.ToJs(options.ResourceResolver, options.JsonSerializer, options.ToJavaScriptOptions);
        await stream.WriteStringAsync(content);
    }
}

public interface ICustomElement : IDependency, IInlineImport
{
    string Tag { get; }
    Action<ModuleBuilder> BuildModule { get; }
}

/// <summary>
/// Keeps on-the-spot custom element definitions 
/// </summary>
public class CustomElement : JsFragment, ICustomElement
{
    public string Tag { get; }
    public Action<ModuleBuilder> BuildModule { get; }

    public CustomElement(string tag, Action<ModuleBuilder> buildModule): base($"custom-element-{tag}", buildModule)
    {
        this.Tag = tag;
    }

    //void IInlineImport.Import(HtmlBuilder b)
    //{
    //    b.HeadAppend(
    //        b.HtmlScriptModule(
    //            b =>
    //            {
    //            },
    //            BuildModule));
    //}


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

    private readonly Lazy<IReadOnlyList<IDependency>> requiredDependencies;

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies.Value;

    public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>() { this };

    public CustomElement()
    {
        this.BuildModule = this.BuildCustomElement;
        this.Tag = CustomElementExtensions.GetCustomElementTagName(this.GetType());
        this.DependencyId = $"custom-element-{this.Tag}";
        this.requiredDependencies = new Lazy<IReadOnlyList<IDependency>>(() =>
        {
            var moduleBuilder = new ModuleBuilder(IdentityResolver.Instance);
            this.BuildModule(moduleBuilder);
            return moduleBuilder.RequiredDependencies;
        });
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
        return new RootControl() { RootVirtualNode = rootLayoutBuilder.Tag(this.layoutRootTag, setProps,  children) };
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

    void IInlineImport.Import(HtmlBuilder b)
    {

        b.HeadAppend(
            b.HtmlScriptModule(
                b =>
                {
                },
                BuildModule));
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
        b.Require(new JsFragment(customElement.Tag, customElement.BuildModule));
        return customElement;
    }
}
