using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h2 tag
/// </summary>
public partial class HtmlH2
{

}
public static partial class HtmlH2Control
{
    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH2(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH2>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH2(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH2(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH2>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH2(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH2>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH2>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH2>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h2", setProps, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH2>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h2", setProps, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH2(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a virtual "h2" node
    /// </summary>
    public static Var<IVNode> HtmlH2(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH2>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h2", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h2" node
    /// </summary>
    public static Var<IVNode> HtmlH2(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH2>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h2", buildProps, children);
    }
}
public static partial class HtmlH2Extensions
{
}