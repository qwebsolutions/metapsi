using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML figure tag
/// </summary>
public partial class HtmlFigure
{

}
public static partial class HtmlFigureControl
{
    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigure(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFigure>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigure(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigure(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFigure>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFigure(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFigure>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFigure>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFigure>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("figure", setProps, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFigure>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figure", setProps, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a virtual "figure" node
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFigure>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("figure", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "figure" node
    /// </summary>
    public static Var<IVNode> HtmlFigure(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFigure>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("figure", buildProps, children);
    }
}
public static partial class HtmlFigureExtensions
{
}