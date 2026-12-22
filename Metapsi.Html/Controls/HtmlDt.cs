using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dt tag
/// </summary>
public partial class HtmlDt
{

}
public static partial class HtmlDtControl
{
    /// <summary>
    /// Builds a "dt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDt(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDt>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("dt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDt(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("dt", children);
    }

    /// <summary>
    /// Builds a "dt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDt(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDt>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDt(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dt", children);
    }

    /// <summary>
    /// Builds a "dt" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDt>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("dt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dt" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDt>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDt>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("dt", setProps, children);
    }

    /// <summary>
    /// Builds a "dt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("dt", children);
    }

    /// <summary>
    /// Builds a "dt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDt>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dt", setProps, children);
    }

    /// <summary>
    /// Builds a "dt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDt(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dt", children);
    }

    /// <summary>
    /// Builds a virtual "dt" node
    /// </summary>
    public static Var<IVNode> HtmlDt(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDt>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("dt", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dt" node
    /// </summary>
    public static Var<IVNode> HtmlDt(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDt>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dt", buildProps, children);
    }
}
public static partial class HtmlDtExtensions
{
}