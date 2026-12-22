using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML samp tag
/// </summary>
public partial class HtmlSamp
{

}
public static partial class HtmlSampControl
{
    /// <summary>
    /// Builds a "samp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSamp(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSamp>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("samp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "samp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSamp(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("samp", children);
    }

    /// <summary>
    /// Builds a "samp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSamp(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSamp>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("samp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "samp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSamp(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("samp", children);
    }

    /// <summary>
    /// Builds a "samp" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSamp>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("samp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "samp" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSamp>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("samp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "samp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSamp>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("samp", setProps, children);
    }

    /// <summary>
    /// Builds a "samp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("samp", children);
    }

    /// <summary>
    /// Builds a "samp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSamp>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("samp", setProps, children);
    }

    /// <summary>
    /// Builds a "samp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("samp", children);
    }

    /// <summary>
    /// Builds a virtual "samp" node
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSamp>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("samp", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "samp" node
    /// </summary>
    public static Var<IVNode> HtmlSamp(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSamp>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("samp", buildProps, children);
    }
}
public static partial class HtmlSampExtensions
{
}