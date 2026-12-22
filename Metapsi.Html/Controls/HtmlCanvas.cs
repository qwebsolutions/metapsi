using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML canvas tag
/// </summary>
public partial class HtmlCanvas
{

}
public static partial class HtmlCanvasControl
{
    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCanvas(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCanvas>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCanvas(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCanvas(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCanvas>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCanvas(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCanvas>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCanvas>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCanvas>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("canvas", setProps, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCanvas>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("canvas", setProps, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a virtual "canvas" node
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCanvas>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("canvas", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "canvas" node
    /// </summary>
    public static Var<IVNode> HtmlCanvas(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCanvas>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("canvas", buildProps, children);
    }
}
public static partial class HtmlCanvasExtensions
{
}