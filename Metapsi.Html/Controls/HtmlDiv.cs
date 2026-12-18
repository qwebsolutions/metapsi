using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML div tag
/// </summary>
public partial class HtmlDiv
{

}
public static partial class HtmlDivControl
{
    /// <summary>
    /// Builds a "div" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDiv(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDiv>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("div", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "div" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDiv(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("div", children);
    }

    /// <summary>
    /// Builds a "div" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDiv(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDiv>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("div", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "div" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDiv(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("div", children);
    }

    /// <summary>
    /// Builds a "div" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDiv>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("div", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "div" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDiv>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("div", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "div" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDiv>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("div", setProps, children);
    }

    /// <summary>
    /// Builds a "div" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("div", children);
    }

    /// <summary>
    /// Builds a "div" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDiv>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("div", setProps, children);
    }

    /// <summary>
    /// Builds a "div" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("div", children);
    }

    /// <summary>
    /// Builds a virtual "div" node
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDiv>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("div", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "div" node
    /// </summary>
    public static Var<IVNode> HtmlDiv(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDiv>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("div", buildProps, children);
    }
}
public static partial class HtmlDivExtensions
{
}