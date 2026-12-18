using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML video tag
/// </summary>
public partial class HtmlVideo
{

}
public static partial class HtmlVideoControl
{
    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVideo(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlVideo>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVideo(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVideo(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlVideo>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVideo(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlVideo>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlVideo>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlVideo>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("video", setProps, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlVideo>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("video", setProps, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a virtual "video" node
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlVideo>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("video", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "video" node
    /// </summary>
    public static Var<IVNode> HtmlVideo(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlVideo>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("video", buildProps, children);
    }
}
public static partial class HtmlVideoExtensions
{
}