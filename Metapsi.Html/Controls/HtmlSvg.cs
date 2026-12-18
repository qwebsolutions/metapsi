using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML svg tag
/// </summary>
public partial class HtmlSvg
{

}
public static partial class HtmlSvgControl
{
    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSvg(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSvg>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSvg(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSvg(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSvg>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSvg(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSvg>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSvg>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSvg>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("svg", setProps, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSvg>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("svg", setProps, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a virtual "svg" node
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSvg>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("svg", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "svg" node
    /// </summary>
    public static Var<IVNode> HtmlSvg(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSvg>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("svg", buildProps, children);
    }
}
public static partial class HtmlSvgExtensions
{
}