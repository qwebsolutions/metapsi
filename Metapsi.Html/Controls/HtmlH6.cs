using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h6 tag
/// </summary>
public partial class HtmlH6
{

}
public static partial class HtmlH6Control
{
    /// <summary>
    /// Builds a "h6" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH6(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH6>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h6", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h6" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH6(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h6", children);
    }

    /// <summary>
    /// Builds a "h6" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH6(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH6>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h6", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h6" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH6(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h6", children);
    }

    /// <summary>
    /// Builds a "h6" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH6>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h6", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h6" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH6>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h6", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h6" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH6>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h6", setProps, children);
    }

    /// <summary>
    /// Builds a "h6" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h6", children);
    }

    /// <summary>
    /// Builds a "h6" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH6>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h6", setProps, children);
    }

    /// <summary>
    /// Builds a "h6" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH6(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h6", children);
    }

    /// <summary>
    /// Builds a virtual "h6" node
    /// </summary>
    public static Var<IVNode> HtmlH6(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH6>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h6", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h6" node
    /// </summary>
    public static Var<IVNode> HtmlH6(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH6>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h6", buildProps, children);
    }
}
public static partial class HtmlH6Extensions
{
}