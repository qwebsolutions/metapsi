using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rt tag
/// </summary>
public partial class HtmlRt
{

}
public static partial class HtmlRtControl
{
    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRt(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRt>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRt(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRt(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRt>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRt(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRt>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRt>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRt>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("rt", setProps, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRt>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rt", setProps, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRt(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a virtual "rt" node
    /// </summary>
    public static Var<IVNode> HtmlRt(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRt>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("rt", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rt" node
    /// </summary>
    public static Var<IVNode> HtmlRt(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRt>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rt", buildProps, children);
    }
}
public static partial class HtmlRtExtensions
{
}