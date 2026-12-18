using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML header tag
/// </summary>
public partial class HtmlHeader
{

}
public static partial class HtmlHeaderControl
{
    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHeader(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHeader>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHeader(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHeader(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHeader>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHeader(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHeader>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHeader>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHeader>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("header", setProps, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHeader>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("header", setProps, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a virtual "header" node
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHeader>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("header", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "header" node
    /// </summary>
    public static Var<IVNode> HtmlHeader(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHeader>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("header", buildProps, children);
    }
}
public static partial class HtmlHeaderExtensions
{
}