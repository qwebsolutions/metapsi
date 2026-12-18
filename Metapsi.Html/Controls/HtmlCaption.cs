using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML caption tag
/// </summary>
public partial class HtmlCaption
{

}
public static partial class HtmlCaptionControl
{
    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCaption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCaption>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCaption(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCaption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCaption>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCaption(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCaption>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCaption>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCaption>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("caption", setProps, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCaption>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("caption", setProps, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a virtual "caption" node
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCaption>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("caption", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "caption" node
    /// </summary>
    public static Var<IVNode> HtmlCaption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCaption>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("caption", buildProps, children);
    }
}
public static partial class HtmlCaptionExtensions
{
}