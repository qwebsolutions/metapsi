using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML track tag
/// </summary>
public partial class HtmlTrack
{

}
public static partial class HtmlTrackControl
{
    /// <summary>
    /// Builds a "track" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTrack(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTrack>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("track", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "track" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTrack(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("track", children);
    }

    /// <summary>
    /// Builds a "track" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTrack(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTrack>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("track", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "track" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTrack(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("track", children);
    }

    /// <summary>
    /// Builds a "track" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTrack>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("track", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "track" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTrack>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("track", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "track" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTrack>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("track", setProps, children);
    }

    /// <summary>
    /// Builds a "track" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("track", children);
    }

    /// <summary>
    /// Builds a "track" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTrack>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("track", setProps, children);
    }

    /// <summary>
    /// Builds a "track" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("track", children);
    }

    /// <summary>
    /// Builds a virtual "track" node
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTrack>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("track", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "track" node
    /// </summary>
    public static Var<IVNode> HtmlTrack(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTrack>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("track", buildProps, children);
    }
}
public static partial class HtmlTrackExtensions
{
}