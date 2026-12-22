using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML td tag
/// </summary>
public partial class HtmlTd
{

}
public static partial class HtmlTdControl
{
    /// <summary>
    /// Builds a "td" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTd>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("td", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "td" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTd(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("td", children);
    }

    /// <summary>
    /// Builds a "td" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTd>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("td", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "td" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTd(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("td", children);
    }

    /// <summary>
    /// Builds a "td" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTd>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("td", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "td" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTd>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("td", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "td" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTd>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("td", setProps, children);
    }

    /// <summary>
    /// Builds a "td" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("td", children);
    }

    /// <summary>
    /// Builds a "td" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTd>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("td", setProps, children);
    }

    /// <summary>
    /// Builds a "td" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTd(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("td", children);
    }

    /// <summary>
    /// Builds a virtual "td" node
    /// </summary>
    public static Var<IVNode> HtmlTd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTd>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("td", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "td" node
    /// </summary>
    public static Var<IVNode> HtmlTd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTd>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("td", buildProps, children);
    }
}
public static partial class HtmlTdExtensions
{
}