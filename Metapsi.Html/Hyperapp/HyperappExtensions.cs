using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Metapsi.Html;

public class HyperappCounterNode : IHtmlNode
{
    public int Counter { get; set; } = 0;
    bool IHtmlNode.IsEquivalentTo(IHtmlNode other)
    {
        if (other == null)
            return false;
        // One per HtmlBuilder
        return other is HyperappCounterNode;
    }

    string IHtmlNode.ToHtml(ToHtmlOptions options)
    {
        // Does not render, is just a tracker
        return string.Empty;
    }

    public static string GetCounterId(HtmlBuilder b)
    {
        
        HyperappCounterNode hCounter = null;
        var existing = b.Head.Children.SingleOrDefault(x => x is HyperappCounterNode);
        if (existing == null)
        {
            hCounter = new HyperappCounterNode();
            b.Head.AddChild(hCounter);
        }
        else
        {
            hCounter = (HyperappCounterNode)existing;
        }
        var hyperappId = $"id-hyperapp-{hCounter.Counter}";
        hCounter.Counter++;
        return hyperappId;
    }
}

/// <summary>
/// 
/// </summary>
public static partial class HyperappExtensions
{
    public static readonly ResourceIdentifier HyperappJs = EmbeddedResource.Identifier(typeof(HyperType).Assembly, ResourceIdentifier.DynamicVersion, "hyperapp.js");

    /// <summary>
    /// Imports 'app' from hyperapp
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <returns></returns>
    public static Var<Func<HyperType.App<TModel>, HyperType.Dispatcher>> ImportHyperapp<TModel>(this SyntaxBuilder b)
    {
        var resource = b.ResolvePath(HyperappJs);
        var app = b.ImportName<Func<HyperType.App<TModel>, HyperType.Dispatcher>>(resource, "app");
        return app;
    }

    /// <summary>
    /// Initializes and mounts a Hyperapp application.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="appConfig"></param>
    /// <returns>The dispatch function your app uses.</returns>
    public static Var<HyperType.Dispatcher> Hyperapp<TModel>(
        this SyntaxBuilder b,
        Var<HyperType.App<TModel>> appConfig)
    {
        var app = ImportHyperapp<TModel>(b);
        return b.Call(app, appConfig);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="mountNodeId"></param>
    /// <param name="init"></param>
    /// <param name="view"></param>
    /// <param name="subscriptions"></param>
    /// <returns></returns>
    public static IHtmlNode Hyperapp<TModel>(
        HtmlBuilder b,
        string mountNodeId,
        Func<SyntaxBuilder, Var<HyperType.Init>> init = null,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view = null,
        Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> subscriptions = null)
    {
        //var jsFragment = new JsFragment($"hyperapp-{mountNodeId}", b =>
        //{
        //    b.Call(b =>
        //    {
        //        var appConfig = b.NewObj().As<HyperType.App<TModel>>();
        //        if (init != null)
        //        {
        //            b.Set(appConfig, x => x.init, b.Call(init));
        //        }
        //        if (view != null)
        //        {
        //            b.Set(appConfig, x => x.view, b.Def(view));
        //        }
        //        b.Set(appConfig, x => x.node, b.GetElementById(b.Const(mountNodeId)));
        //        if (subscriptions != null)
        //        {
        //            b.Set(appConfig, x => x.subscriptions, b.Call(subscriptions));
        //        }

        //        b.Hyperapp(appConfig); ;
        //    });
        //});

        ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        moduleBuilder.Call(b =>
        {
            var appConfig = b.NewObj().As<HyperType.App<TModel>>();
            if (init != null)
            {
                b.Set(appConfig, x => x.init, b.Call(init));
            }
            if (view != null)
            {
                b.Set(appConfig, x => x.view, b.Def(view));
            }
            b.Set(appConfig, x => x.node, b.GetElementById(b.Const(mountNodeId)));
            if (subscriptions != null)
            {
                b.Set(appConfig, x => x.subscriptions, b.Call(subscriptions));
            }

            b.Hyperapp(appConfig);
        });

        b.Require(new JsFragment($"hyperapp-{mountNodeId}", moduleBuilder.Module, moduleBuilder.RequiredDependencies));

        //b.Require(jsFragment);

        //ModuleBuilder moduleBuilder = new ModuleBuilder(b.Dependencies, b.ResourceResolver);


        //b.HeadAppend(b.HtmlScript(
        //    b =>
        //    {
        //        b.SetTypeModule();
        //    },
        //    new JsModuleNode()
        //    {
        //        Module = moduleBuilder.Module
        //    }));

        return b.HtmlDiv(
            b =>
            {
                b.SetId(mountNodeId);
            });
    }

    //public static IHtmlNode Hyperapp<TModel>(
    //    HtmlBuilder b,
    //    Func<SyntaxBuilder, Var<HyperType.Dispatcher>> startHyperapp)
    //{

    //    throw new NotImplementedException();

    //    //b.Require(new JsFragment( startHyperapp));
    //    //ModuleBuilder moduleBuilder = new ModuleBuilder(b.Dependencies, b.ResourceResolver);
    //    //var main = moduleBuilder.AddFunction<HyperType.Dispatcher>("main", b =>
    //    //{
    //    //    var appConfig = b.NewObj().As<HyperType.App<TModel>>();
    //    //    if (init != null)
    //    //    {
    //    //        b.Set(appConfig, x => x.init, b.Call(init));
    //    //    }
    //    //    if (view != null)
    //    //    {
    //    //        b.Set(appConfig, x => x.view, b.Def(view));
    //    //    }
    //    //    b.Set(appConfig, x => x.node, b.GetElementById(b.Const(mountNodeId)));
    //    //    if (subscriptions != null)
    //    //    {
    //    //        b.Set(appConfig, x => x.subscriptions, b.Call(subscriptions));
    //    //    }

    //    //    return b.Hyperapp(appConfig); ;
    //    //});
    //    //moduleBuilder.Call(b =>
    //    //{
    //    //    b.Call(main);
    //    //});

    //    //b.HeadAppend(b.HtmlScript(
    //    //    b =>
    //    //    {
    //    //        b.SetTypeModule();
    //    //    },
    //    //    new JsModuleNode()
    //    //    {
    //    //        Module = moduleBuilder.Module
    //    //    }));

    //    //return b.HtmlDiv(
    //    //    b =>
    //    //    {
    //    //        b.SetId(mountNodeId);
    //    //    });
    //}


    public static IHtmlNode ClientSide<TModel>(
        HtmlBuilder b,
        string mountNodeId,
        Func<SyntaxBuilder, Var<HyperType.Init>> init = null,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view = null,
        Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> subscriptions = null)
    {
        return Hyperapp(b, mountNodeId, init, view, subscriptions);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="init"></param>
    /// <param name="view"></param>
    /// <param name="subscriptions"></param>
    /// <returns></returns>
    public static IHtmlNode Hyperapp<TModel>(
        HtmlBuilder b,
        Func<SyntaxBuilder, Var<HyperType.Init>> init = null,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view = null,
        Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> subscriptions = null)
    {
        string mountNodeId = HyperappCounterNode.GetCounterId(b);
        return Hyperapp(b, mountNodeId, init, view, subscriptions);
    }

    public static IHtmlNode ClientSide<TModel>(
        HtmlBuilder b,
        Func<SyntaxBuilder, Var<HyperType.Init>> init = null,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view = null,
        Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> subscriptions = null)
    {
        return Hyperapp(b, init, view, subscriptions);
    }

    public static IHtmlNode Hyperapp<TModel>(
        this HtmlBuilder b,
        Func<SyntaxBuilder, Var<HyperType.Init>> init,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        return Hyperapp(b, init, view, b => b.MakeSubscriptions(subscriptions));
    }

    public static IHtmlNode ClientSide<TModel>(
        this HtmlBuilder b,
        Func<SyntaxBuilder, Var<HyperType.Init>> init,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        return Hyperapp(b, init, view, subscriptions);
    }

    public static IHtmlNode Hyperapp<TModel>(
        this HtmlBuilder b,
        TModel model,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        return b.Hyperapp(
            init: b => b.MakeInit(b.Const(model)),
            view: view,
            subscriptions: subscriptions);
    }

    public static IHtmlNode ClientSide<TModel>(
        this HtmlBuilder b,
        TModel model,
        Func<ClientLayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        return Hyperapp(b, model, view, subscriptions);
    }

    public static IHtmlNode ClientSide<TModel>(
        this HtmlBuilder b,
        TModel model,
        Func<ILayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        var serverBuilder = new ServerLayoutBuilder(b);
        var serverNode = view(serverBuilder, serverBuilder.Const(model));
        ServerVar<IVNode> serverNodeVar = serverNode as ServerVar<IVNode>;
        if (serverNodeVar == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }
        var tag = serverNodeVar.ServerSideValue as HtmlTag;
        string mountNodeId = HyperappCounterNode.GetCounterId(b);
        b.AddAttributes(
            tag,
            b =>
            {
                b.SetId(mountNodeId);
            });

        var moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        moduleBuilder.Call(
            b =>
            {
                var node = b.GetElementById(mountNodeId);

                b.Hyperapp(b.NewObj<HyperType.App<TModel>>(
                    b =>
                    {
                        b.Set(x => x.init, b.Const(model).As<HyperType.Init>());
                        b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<TModel> model) =>
                        {
                            return view(b, model);
                        }));
                        b.Set(x => x.node, node);
                        // TODO: Subscriptions not implemented
                    }));
            });

        b.Require(new JsFragment($"inline-client-side-{mountNodeId}", moduleBuilder.Module, moduleBuilder.RequiredDependencies));

        //b.Require(new JsFragment(mountNodeId, b =>
        //{
        //    b.Call(b =>
        //    {
        //        var node = b.GetElementById(mountNodeId);

        //        b.Hyperapp(b.NewObj<HyperType.App<TModel>>(
        //            b =>
        //            {
        //                b.Set(x => x.init, b.Const(model).As<HyperType.Init>());
        //                b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<TModel> model) =>
        //                {
        //                    return view(b, model);
        //                }));
        //                b.Set(x => x.node, node);
        //                // TODO: Subscriptions not implemented
        //            }));
        //    });
        //}));

        return tag;
        //return Hyperapp(
        //    b, 
        //    model,view, subscriptions);
    }

    public static Var<Func<TModel, List<HyperType.Subscription>>> MakeSubscriptions<TModel>(
        this ISyntaxBuilder b,
        Var<List<Func<TModel, HyperType.Subscription>>> subscriptions)
    {
        return b.Def((SyntaxBuilder b, Var<TModel> model) =>
        {
            var appSubscriptions = b.NewCollection<HyperType.Subscription>();
            b.Foreach(subscriptions, (b, subscription) =>
            {
                b.Push(appSubscriptions, b.Call(subscription, model));
            });
            return appSubscriptions;
        });
    }

    public static Var<Func<TModel, List<HyperType.Subscription>>> MakeSubscriptions<TModel>(
        this ISyntaxBuilder b,
        List<Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>> subscriptions)
    {
        return b.MakeSubscriptions(b.List(subscriptions.Select(x => b.Def(x))));
    }

    public static Var<Func<TModel, List<HyperType.Subscription>>> MakeSubscriptions<TModel>(
        this ISyntaxBuilder b,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        return b.MakeSubscriptions(subscriptions.ToList());
    }

    /// <summary>
    /// Sets the initial state directly.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="model"></param>
    public static void SetInitModel<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<TModel> model)
    {
        b.Set(x => x.init, b.MakeInit(model));
    }

    /// <summary>
    /// Sets the initial state directly
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="model"></param>
    public static void SetInitModel<TModel>(this PropsBuilder<HyperType.App<TModel>> b, TModel model)
    {
        b.Set(x => x.init, b.MakeInit(b.Const(model)));
    }

    /// <summary>
    /// Runs the given Action. This form is useful when the action can be reused later. The state passed to the action in this case is undefined.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="action"></param>
    public static void SetInitAction<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<HyperType.Action<TModel>> action)
    {
        b.Set(x => x.init, b.MakeInit(action));
    }

    /// <summary>
    /// Sets the initial state and then runs the given list of effects.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="stateWithEffects"></param>
    public static void SetInitEffects<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<HyperType.StateWithEffects> stateWithEffects)
    {
        b.Set(x => x.init, b.MakeInit(stateWithEffects));
    }

    /// <summary>
    /// The top-level view that represents the app as a whole. 
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="render"></param>
    public static void SetView<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<Func<TModel, IVNode>> render)
    {
        b.Set(x => x.view, render);
    }

    /// <summary>
    /// The DOM element to render the virtual DOM over (the mount node). The given element is replaced by a Hyperapp application. 
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="node"></param>
    public static void SetNode<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<Element> node)
    {
        b.Set(x => x.node, node);
    }

    /// <summary>
    /// A function that returns an array of subscriptions for a given state.
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="subscriptions"></param>
    public static void SetSubscriptions<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Var<Func<TModel, List<HyperType.Subscription>>> subscriptions)
    {
        b.Set(x=>x.subscriptions, subscriptions);
    }

    /// <summary>
    /// Sets subscriptions
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="buildSubscriptions"></param>
    public static void SetSubscriptions<TModel>(this PropsBuilder<HyperType.App<TModel>> b, Action<PropsBuilder<List<Func<TModel, HyperType.Subscription>>>> buildSubscriptions)
    {
        var subscriptions = b.SetProps(b.NewCollection<Func<TModel, HyperType.Subscription>>(), buildSubscriptions);
        b.Set(x => x.subscriptions, b.MakeSubscriptions(subscriptions));
    }

    /// <summary>
    /// Adds subscription
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="subscription"></param>
    public static void AddSubscription<TModel>(this PropsBuilder<List<Func<TModel, HyperType.Subscription>>> b, Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>> subscription)
    {
        b.Push(b.Props, b.Def(subscription));
    }

    /// <summary>
    /// Adds subscription
    /// </summary>
    /// <typeparam name="TModel"></typeparam>
    /// <param name="b"></param>
    /// <param name="subscription"></param>
    public static void AddSubscription<TModel>(this PropsBuilder<List<Func<TModel, HyperType.Subscription>>> b, Func<SyntaxBuilder, Var<HyperType.Subscription>> subscription)
    {
        b.Push(b.Props, b.Def((SyntaxBuilder b, Var<TModel> model) => b.Call(subscription)));
    }
}
