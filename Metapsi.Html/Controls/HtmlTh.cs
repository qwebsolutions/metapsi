using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML th tag
/// </summary>
public partial class HtmlTh
{

}
public static partial class HtmlThControl
{
    /// <summary>
    /// Builds a "th" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTh(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTh>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("th", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "th" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTh(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("th", children);
    }

    /// <summary>
    /// Builds a "th" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTh(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTh>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("th", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "th" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTh(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("th", children);
    }

    /// <summary>
    /// Builds a "th" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTh>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("th", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "th" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTh>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("th", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "th" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTh>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("th", setProps, children);
    }

    /// <summary>
    /// Builds a "th" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("th", children);
    }

    /// <summary>
    /// Builds a "th" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTh>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("th", setProps, children);
    }

    /// <summary>
    /// Builds a "th" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTh(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("th", children);
    }

    /// <summary>
    /// Builds a virtual "th" node
    /// </summary>
    public static Var<IVNode> HtmlTh(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTh>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("th", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "th" node
    /// </summary>
    public static Var<IVNode> HtmlTh(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTh>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("th", buildProps, children);
    }
}
public static partial class HtmlThExtensions
{
}