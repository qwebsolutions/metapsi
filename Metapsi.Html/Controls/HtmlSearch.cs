using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML search tag
/// </summary>
public partial class HtmlSearch
{

}
public static partial class HtmlSearchControl
{
    /// <summary>
    /// Builds a "search" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSearch(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSearch>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("search", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "search" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSearch(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("search", children);
    }

    /// <summary>
    /// Builds a "search" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSearch(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSearch>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("search", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "search" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSearch(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("search", children);
    }

    /// <summary>
    /// Builds a "search" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSearch>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("search", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "search" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSearch>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("search", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "search" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSearch>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("search", setProps, children);
    }

    /// <summary>
    /// Builds a "search" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("search", children);
    }

    /// <summary>
    /// Builds a "search" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSearch>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("search", setProps, children);
    }

    /// <summary>
    /// Builds a "search" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("search", children);
    }

    /// <summary>
    /// Builds a virtual "search" node
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSearch>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("search", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "search" node
    /// </summary>
    public static Var<IVNode> HtmlSearch(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSearch>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("search", buildProps, children);
    }
}
public static partial class HtmlSearchExtensions
{
}