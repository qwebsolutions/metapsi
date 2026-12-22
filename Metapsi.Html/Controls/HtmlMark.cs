using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML mark tag
/// </summary>
public partial class HtmlMark
{

}
public static partial class HtmlMarkControl
{
    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMark(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMark>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMark(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMark(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMark>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMark(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMark>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMark>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMark>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("mark", setProps, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMark>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("mark", setProps, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMark(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a virtual "mark" node
    /// </summary>
    public static Var<IVNode> HtmlMark(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMark>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("mark", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "mark" node
    /// </summary>
    public static Var<IVNode> HtmlMark(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMark>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("mark", buildProps, children);
    }
}
public static partial class HtmlMarkExtensions
{
}