using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tr tag
/// </summary>
public partial class HtmlTr
{

}
public static partial class HtmlTrControl
{
    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTr>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTr(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTr>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTr(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTr>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTr>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTr>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("tr", setProps, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTr>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tr", setProps, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTr(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a virtual "tr" node
    /// </summary>
    public static Var<IVNode> HtmlTr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTr>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("tr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tr" node
    /// </summary>
    public static Var<IVNode> HtmlTr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTr>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tr", buildProps, children);
    }
}
public static partial class HtmlTrExtensions
{
}