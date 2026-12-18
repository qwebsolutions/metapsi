using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h4 tag
/// </summary>
public partial class HtmlH4
{

}
public static partial class HtmlH4Control
{
    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH4(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH4>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH4(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH4(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH4>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH4(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH4>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH4>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH4>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h4", setProps, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH4>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h4", setProps, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH4(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a virtual "h4" node
    /// </summary>
    public static Var<IVNode> HtmlH4(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH4>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h4", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h4" node
    /// </summary>
    public static Var<IVNode> HtmlH4(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH4>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h4", buildProps, children);
    }
}
public static partial class HtmlH4Extensions
{
}