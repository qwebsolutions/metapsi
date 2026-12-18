using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML footer tag
/// </summary>
public partial class HtmlFooter
{

}
public static partial class HtmlFooterControl
{
    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFooter(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFooter>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFooter(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFooter(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFooter>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFooter(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFooter>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFooter>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFooter>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("footer", setProps, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFooter>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("footer", setProps, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a virtual "footer" node
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFooter>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("footer", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "footer" node
    /// </summary>
    public static Var<IVNode> HtmlFooter(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFooter>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("footer", buildProps, children);
    }
}
public static partial class HtmlFooterExtensions
{
}