using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML s tag
/// </summary>
public partial class HtmlS
{

}
public static partial class HtmlSControl
{
    /// <summary>
    /// Builds a "s" HTML tag
    /// </summary>
    public static IHtmlNode HtmlS(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlS>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("s", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "s" HTML tag
    /// </summary>
    public static IHtmlNode HtmlS(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("s", children);
    }

    /// <summary>
    /// Builds a "s" HTML tag
    /// </summary>
    public static IHtmlNode HtmlS(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlS>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("s", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "s" HTML tag
    /// </summary>
    public static IHtmlNode HtmlS(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("s", children);
    }

    /// <summary>
    /// Builds a "s" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlS>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("s", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "s" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlS>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("s", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "s" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlS>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("s", setProps, children);
    }

    /// <summary>
    /// Builds a "s" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("s", children);
    }

    /// <summary>
    /// Builds a "s" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlS>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("s", setProps, children);
    }

    /// <summary>
    /// Builds a "s" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlS(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("s", children);
    }

    /// <summary>
    /// Builds a virtual "s" node
    /// </summary>
    public static Var<IVNode> HtmlS(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlS>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("s", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "s" node
    /// </summary>
    public static Var<IVNode> HtmlS(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlS>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("s", buildProps, children);
    }
}
public static partial class HtmlSExtensions
{
}