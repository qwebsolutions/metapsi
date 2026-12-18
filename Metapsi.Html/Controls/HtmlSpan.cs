using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML span tag
/// </summary>
public partial class HtmlSpan
{

}
public static partial class HtmlSpanControl
{
    /// <summary>
    /// Builds a "span" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSpan(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSpan>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("span", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "span" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSpan(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("span", children);
    }

    /// <summary>
    /// Builds a "span" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSpan(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSpan>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("span", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "span" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSpan(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("span", children);
    }

    /// <summary>
    /// Builds a "span" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSpan>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("span", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "span" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSpan>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("span", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "span" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSpan>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("span", setProps, children);
    }

    /// <summary>
    /// Builds a "span" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("span", children);
    }

    /// <summary>
    /// Builds a "span" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSpan>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("span", setProps, children);
    }

    /// <summary>
    /// Builds a "span" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("span", children);
    }

    /// <summary>
    /// Builds a virtual "span" node
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSpan>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("span", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "span" node
    /// </summary>
    public static Var<IVNode> HtmlSpan(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSpan>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("span", buildProps, children);
    }
}
public static partial class HtmlSpanExtensions
{
}