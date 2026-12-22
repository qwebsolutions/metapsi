using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML img tag
/// </summary>
public partial class HtmlImg
{

}
public static partial class HtmlImgControl
{
    /// <summary>
    /// Builds a "img" HTML tag
    /// </summary>
    public static IHtmlNode HtmlImg(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlImg>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("img", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "img" HTML tag
    /// </summary>
    public static IHtmlNode HtmlImg(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("img", children);
    }

    /// <summary>
    /// Builds a "img" HTML tag
    /// </summary>
    public static IHtmlNode HtmlImg(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlImg>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("img", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "img" HTML tag
    /// </summary>
    public static IHtmlNode HtmlImg(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("img", children);
    }

    /// <summary>
    /// Builds a "img" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlImg>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("img", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "img" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlImg>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("img", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "img" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlImg>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("img", setProps, children);
    }

    /// <summary>
    /// Builds a "img" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("img", children);
    }

    /// <summary>
    /// Builds a "img" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlImg>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("img", setProps, children);
    }

    /// <summary>
    /// Builds a "img" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlImg(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("img", children);
    }

    /// <summary>
    /// Builds a virtual "img" node
    /// </summary>
    public static Var<IVNode> HtmlImg(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlImg>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("img", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "img" node
    /// </summary>
    public static Var<IVNode> HtmlImg(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlImg>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("img", buildProps, children);
    }
}
public static partial class HtmlImgExtensions
{
}