using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h3 tag
/// </summary>
public partial class HtmlH3
{

}
public static partial class HtmlH3Control
{
    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH3(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH3>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH3(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH3(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH3>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH3(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH3>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH3>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH3>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h3", setProps, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH3>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h3", setProps, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH3(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a virtual "h3" node
    /// </summary>
    public static Var<IVNode> HtmlH3(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH3>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h3", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h3" node
    /// </summary>
    public static Var<IVNode> HtmlH3(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH3>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h3", buildProps, children);
    }
}
public static partial class HtmlH3Extensions
{
}