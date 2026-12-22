using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML abbr tag
/// </summary>
public partial class HtmlAbbr
{

}
public static partial class HtmlAbbrControl
{
    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAbbr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAbbr>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAbbr(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAbbr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAbbr>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAbbr(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAbbr>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAbbr>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAbbr>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("abbr", setProps, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAbbr>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("abbr", setProps, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a virtual "abbr" node
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAbbr>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("abbr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "abbr" node
    /// </summary>
    public static Var<IVNode> HtmlAbbr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAbbr>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("abbr", buildProps, children);
    }
}
public static partial class HtmlAbbrExtensions
{
}