using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rtc tag
/// </summary>
public partial class HtmlRtc
{

}
public static partial class HtmlRtcControl
{
    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRtc(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRtc>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRtc(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRtc(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRtc>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRtc(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRtc>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRtc>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRtc>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("rtc", setProps, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRtc>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rtc", setProps, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a virtual "rtc" node
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRtc>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("rtc", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rtc" node
    /// </summary>
    public static Var<IVNode> HtmlRtc(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRtc>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rtc", buildProps, children);
    }
}
public static partial class HtmlRtcExtensions
{
}