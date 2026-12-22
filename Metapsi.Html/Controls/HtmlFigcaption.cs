using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML figcaption tag
/// </summary>
public partial class HtmlFigcaption
{

}
public static partial class HtmlFigcaptionControl
{
    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigcaption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFigcaption>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigcaption(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigcaption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFigcaption>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigcaption(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFigcaption>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFigcaption>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFigcaption>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("figcaption", setProps, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFigcaption>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figcaption", setProps, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a virtual "figcaption" node
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFigcaption>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("figcaption", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "figcaption" node
    /// </summary>
    public static Var<IVNode> HtmlFigcaption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFigcaption>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figcaption", buildProps, children);
    }
}
public static partial class HtmlFigcaptionExtensions
{
}