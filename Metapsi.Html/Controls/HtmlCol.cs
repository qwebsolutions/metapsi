using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML col tag
/// </summary>
public partial class HtmlCol
{

}
public static partial class HtmlColControl
{
    /// <summary>
    /// Builds a "col" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCol(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCol>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("col", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "col" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCol(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("col", children);
    }

    /// <summary>
    /// Builds a "col" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCol(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCol>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("col", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "col" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCol(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("col", children);
    }

    /// <summary>
    /// Builds a "col" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCol>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("col", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "col" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCol>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("col", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "col" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCol>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("col", setProps, children);
    }

    /// <summary>
    /// Builds a "col" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("col", children);
    }

    /// <summary>
    /// Builds a "col" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCol>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("col", setProps, children);
    }

    /// <summary>
    /// Builds a "col" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCol(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("col", children);
    }

    /// <summary>
    /// Builds a virtual "col" node
    /// </summary>
    public static Var<IVNode> HtmlCol(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCol>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("col", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "col" node
    /// </summary>
    public static Var<IVNode> HtmlCol(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCol>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("col", buildProps, children);
    }
}
public static partial class HtmlColExtensions
{
}