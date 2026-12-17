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
    public static Metapsi.Html.IHtmlNode HtmlAudio(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAudio>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAudio(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAudio(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAudio>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAudio(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAudio>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAudio>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("audio", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAudio>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("audio", setProps, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAudio>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("audio", setProps, children);
    }

    /// <summary>
    /// Builds a "audio" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("audio", children);
    }

    /// <summary>
    /// Builds a virtual "audio" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAudio>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("audio", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "audio" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAudio(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAudio>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("audio", buildProps, children);
    }
}
public static partial class HtmlAudioExtensions
{
}