using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML label tag
/// </summary>
public partial class HtmlLabel
{

}
public static partial class HtmlLabelControl
{
    /// <summary>
    /// Builds a "label" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLabel(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLabel>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("label", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "label" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLabel(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("label", children);
    }

    /// <summary>
    /// Builds a "label" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLabel(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLabel>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("label", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "label" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLabel(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("label", children);
    }

    /// <summary>
    /// Builds a "label" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLabel>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("label", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "label" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLabel>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("label", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "label" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLabel>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("label", setProps, children);
    }

    /// <summary>
    /// Builds a "label" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("label", children);
    }

    /// <summary>
    /// Builds a "label" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLabel>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("label", setProps, children);
    }

    /// <summary>
    /// Builds a "label" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("label", children);
    }

    /// <summary>
    /// Builds a virtual "label" node
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLabel>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("label", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "label" node
    /// </summary>
    public static Var<IVNode> HtmlLabel(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLabel>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("label", buildProps, children);
    }
}
public static partial class HtmlLabelExtensions
{
}