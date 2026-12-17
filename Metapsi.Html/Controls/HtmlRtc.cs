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
    public static Metapsi.Html.IHtmlNode HtmlRtc(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRtc>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRtc(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRtc(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRtc>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRtc(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRtc>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRtc>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rtc", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRtc>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rtc", setProps, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRtc>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rtc", setProps, children);
    }

    /// <summary>
    /// Builds a "rtc" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rtc", children);
    }

    /// <summary>
    /// Builds a virtual "rtc" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRtc>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rtc", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rtc" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRtc(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRtc>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rtc", buildProps, children);
    }
}
public static partial class HtmlRtcExtensions
{
}