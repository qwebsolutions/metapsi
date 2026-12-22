using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML thead tag
/// </summary>
public partial class HtmlThead
{

}
public static partial class HtmlTheadControl
{
    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static IHtmlNode HtmlThead(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlThead>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static IHtmlNode HtmlThead(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static IHtmlNode HtmlThead(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlThead>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static IHtmlNode HtmlThead(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlThead>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlThead>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlThead>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("thead", setProps, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlThead>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("thead", setProps, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlThead(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a virtual "thead" node
    /// </summary>
    public static Var<IVNode> HtmlThead(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlThead>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("thead", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "thead" node
    /// </summary>
    public static Var<IVNode> HtmlThead(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlThead>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("thead", buildProps, children);
    }
}
public static partial class HtmlTheadExtensions
{
}