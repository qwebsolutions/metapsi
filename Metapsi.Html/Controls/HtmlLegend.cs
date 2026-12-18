using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML legend tag
/// </summary>
public partial class HtmlLegend
{

}
public static partial class HtmlLegendControl
{
    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLegend(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLegend>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLegend(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLegend(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLegend>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLegend(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLegend>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLegend>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLegend>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("legend", setProps, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLegend>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("legend", setProps, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a virtual "legend" node
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLegend>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("legend", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "legend" node
    /// </summary>
    public static Var<IVNode> HtmlLegend(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLegend>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("legend", buildProps, children);
    }
}
public static partial class HtmlLegendExtensions
{
}