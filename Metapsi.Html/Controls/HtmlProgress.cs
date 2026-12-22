using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML progress tag
/// </summary>
public partial class HtmlProgress
{

}
public static partial class HtmlProgressControl
{
    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static IHtmlNode HtmlProgress(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlProgress>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static IHtmlNode HtmlProgress(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static IHtmlNode HtmlProgress(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlProgress>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static IHtmlNode HtmlProgress(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlProgress>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlProgress>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlProgress>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("progress", setProps, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlProgress>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("progress", setProps, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a virtual "progress" node
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlProgress>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("progress", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "progress" node
    /// </summary>
    public static Var<IVNode> HtmlProgress(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlProgress>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("progress", buildProps, children);
    }
}
public static partial class HtmlProgressExtensions
{
}