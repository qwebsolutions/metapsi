using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML p tag
/// </summary>
public partial class HtmlP
{

}
public static partial class HtmlPControl
{
    /// <summary>
    /// Builds a "p" HTML tag
    /// </summary>
    public static IHtmlNode HtmlP(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlP>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("p", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "p" HTML tag
    /// </summary>
    public static IHtmlNode HtmlP(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("p", children);
    }

    /// <summary>
    /// Builds a "p" HTML tag
    /// </summary>
    public static IHtmlNode HtmlP(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlP>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("p", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "p" HTML tag
    /// </summary>
    public static IHtmlNode HtmlP(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("p", children);
    }

    /// <summary>
    /// Builds a "p" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlP>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("p", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "p" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlP>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("p", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "p" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlP>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("p", setProps, children);
    }

    /// <summary>
    /// Builds a "p" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("p", children);
    }

    /// <summary>
    /// Builds a "p" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlP>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("p", setProps, children);
    }

    /// <summary>
    /// Builds a "p" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlP(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("p", children);
    }

    /// <summary>
    /// Builds a virtual "p" node
    /// </summary>
    public static Var<IVNode> HtmlP(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlP>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("p", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "p" node
    /// </summary>
    public static Var<IVNode> HtmlP(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlP>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("p", buildProps, children);
    }
}
public static partial class HtmlPExtensions
{
}