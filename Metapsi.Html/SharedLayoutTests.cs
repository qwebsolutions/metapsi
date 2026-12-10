//using Metapsi.Hyperapp;
//using Metapsi.Syntax;
//using System;
//using System.Collections.Generic;

//namespace Metapsi.Html;

//public static partial class SharedLayoutTests
//{
//    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlDiv>> setProps, Var<List<IVNode>> children)
//    {
//        return b.Tag<HtmlDiv>("div", setProps, children);
//    }

//    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlDiv>> setProps, params Var<IVNode>[] children)
//    {
//        return b.HtmlDiv(setProps, b.List(children));
//    }

//    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, params Var<IVNode>[] children)
//    {
//        return b.HtmlDiv(b => { }, b.List(children));
//    }

//    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlDiv>> setProps, Var<List<IVNode>> children)
//    {
//        return b.Tag<HtmlDiv>("span", setProps, children);
//    }

//    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlDiv>> setProps, params Var<IVNode>[] children)
//    {
//        return b.HtmlSpan(setProps, b.List(children));
//    }

//    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, params Var<IVNode>[] children)
//    {
//        return b.HtmlSpan(b => { }, b.List(children));
//    }

//    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlTextarea>> setProps, Var<List<IVNode>> children)
//    {
//        return b.Tag<HtmlTextarea>("textarea", setProps, children);
//    }

//    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlTextarea>> setProps, params Var<IVNode>[] children)
//    {
//        return b.HtmlTextarea(setProps, b.List<IVNode>(children));
//    }

//    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlButton>> setProps, Var<List<IVNode>> children)
//    {
//        return b.Tag<HtmlButton>("button", setProps, children);
//    }

//    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlButton>> setProps)
//    {
//        return b.HtmlButton(setProps, b.List<IVNode>(new List<Var<IVNode>>()));
//    }

//    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlButton>> setProps, params Var<IVNode>[] children)
//    {
//        return b.HtmlButton(setProps, b.List<IVNode>(children));
//    }

//    public static Var<IVNode> HtmlLi(this ILayoutBuilder b, params Var<IVNode>[] children)
//    {
//        return b.Tag<HtmlLi>("li", b => { }, b.List(children));
//    }

//    public static Var<IVNode> HtmlUl(this ILayoutBuilder b, Action<IHtmlPropsBuilder<HtmlUl>> setProps, Var<List<IVNode>> children)
//    {
//        return b.Tag<HtmlUl>("ul", setProps, children);
//    }
//}