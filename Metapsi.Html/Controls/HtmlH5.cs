using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h5 tag
/// </summary>
public partial class HtmlH5
{

}
public static partial class HtmlH5Control
{
    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH5(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH5>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH5(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH5(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH5>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH5(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH5>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH5>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH5>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h5", setProps, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH5>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h5", setProps, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH5(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a virtual "h5" node
    /// </summary>
    public static Var<IVNode> HtmlH5(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH5>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h5", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h5" node
    /// </summary>
    public static Var<IVNode> HtmlH5(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH5>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h5", buildProps, children);
    }
}
public static partial class HtmlH5Extensions
{
}