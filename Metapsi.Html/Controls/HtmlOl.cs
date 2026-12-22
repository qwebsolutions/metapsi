using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ol tag
/// </summary>
public partial class HtmlOl
{

}
public static partial class HtmlOlControl
{
    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOl>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOl(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOl>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOl(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOl>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOl>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOl>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("ol", setProps, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOl>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ol", setProps, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOl(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a virtual "ol" node
    /// </summary>
    public static Var<IVNode> HtmlOl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOl>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("ol", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ol" node
    /// </summary>
    public static Var<IVNode> HtmlOl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOl>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ol", buildProps, children);
    }
}
public static partial class HtmlOlExtensions
{
}