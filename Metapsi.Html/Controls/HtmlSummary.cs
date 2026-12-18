using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML summary tag
/// </summary>
public partial class HtmlSummary
{

}
public static partial class HtmlSummaryControl
{
    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSummary(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSummary>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSummary(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSummary(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSummary>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSummary(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSummary>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSummary>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSummary>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("summary", setProps, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSummary>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("summary", setProps, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a virtual "summary" node
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSummary>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("summary", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "summary" node
    /// </summary>
    public static Var<IVNode> HtmlSummary(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSummary>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("summary", buildProps, children);
    }
}
public static partial class HtmlSummaryExtensions
{
}