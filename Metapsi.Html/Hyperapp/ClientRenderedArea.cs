using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;

namespace Metapsi.Html;

//public class ClientRenderedArea<TModel>
//{
//    public Func<SyntaxBuilder, Var<HyperType.Init>> Init { get; }
//    public Func<LayoutBuilder, Var<TModel>, Var<IVNode>> View { get; }
//    public Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> Subscriptions { get; }

//    //public IHtml GetApp()
//    //{
//    //    b.Call(b =>
//    //    {
//    //        var appConfig = b.NewObj().As<HyperType.App<TModel>>();
//    //        if (this.Init != null)
//    //        {
//    //            b.Set(appConfig, x => x.init, b.Call(this.Init));
//    //        }
//    //        if (view != null)
//    //        {
//    //            b.Set(appConfig, x => x.view, b.Def(view));
//    //        }
//    //        b.Set(appConfig, x => x.node, b.GetElementById(b.Const(mountNodeId)));
//    //        if (subscriptions != null)
//    //        {
//    //            b.Set(appConfig, x => x.subscriptions, b.Call(subscriptions));
//    //        }

//    //        b.Hyperapp(appConfig); ;
//    //    });
//    //}

//    public IHtmlNode Render(
//        HtmlBuilder b,
//        Func<HtmlBuilder, Var<IVNode>> createHostNode,
//        Func<SyntaxBuilder, Var<HyperType.Init>> init,
//        Func<SyntaxBuilder, Var<Element>> getHostNode)
//    {
//        b.Require(new JsFragment())
//    }
//}

public static class ClientRenderedAreaExtensions
{
    //public static Var<Func<Element, HyperType.App<TModel>>> GetAppRunner<TModel>(
    //    Var<HyperType.Init> init,
    //    Var<Func<TModel>, Var<IVNode>> view,
    //public Func<LayoutBuilder, Var<TModel>, Var<IVNode>> View { get; }
    //public Func<SyntaxBuilder, Var<Func<TModel, List<HyperType.Subscription>>>> Subscriptions { get; }
    //    )

}