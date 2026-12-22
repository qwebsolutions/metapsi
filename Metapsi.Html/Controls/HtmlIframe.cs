using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML iframe tag
/// </summary>
public partial class HtmlIframe
{

}
public static partial class HtmlIframeControl
{
    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIframe(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlIframe>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIframe(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIframe(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlIframe>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIframe(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlIframe>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlIframe>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlIframe>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("iframe", setProps, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlIframe>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("iframe", setProps, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a virtual "iframe" node
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlIframe>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("iframe", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "iframe" node
    /// </summary>
    public static Var<IVNode> HtmlIframe(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlIframe>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("iframe", buildProps, children);
    }
}
public static partial class HtmlIframeExtensions
{
}