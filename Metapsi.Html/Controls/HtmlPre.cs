using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML pre tag
/// </summary>
public partial class HtmlPre
{

}
public static partial class HtmlPreControl
{
    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPre(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlPre>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPre(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPre(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlPre>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPre(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlPre>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlPre>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlPre>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("pre", setProps, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlPre>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("pre", setProps, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPre(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a virtual "pre" node
    /// </summary>
    public static Var<IVNode> HtmlPre(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlPre>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("pre", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "pre" node
    /// </summary>
    public static Var<IVNode> HtmlPre(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlPre>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("pre", buildProps, children);
    }
}
public static partial class HtmlPreExtensions
{
}