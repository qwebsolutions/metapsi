using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML audio tag
/// </summary>
public partial class HtmlAudio
{

}
public static partial class HtmlAudioControl
{
    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAudio(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAudio>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAudio(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAudio(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAudio>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAudio(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAudio>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAudio>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAudio>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("audio", setProps, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAudio>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("audio", setProps, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a virtual "audio" node
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAudio>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("audio", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "audio" node
    /// </summary>
    public static Var<IVNode> HtmlAudio(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAudio>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("audio", buildProps, children);
    }
}
public static partial class HtmlAudioExtensions
{
}