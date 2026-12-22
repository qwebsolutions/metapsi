using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ul tag
/// </summary>
public partial class HtmlUl
{

}
public static partial class HtmlUlControl
{
    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static IHtmlNode HtmlUl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlUl>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static IHtmlNode HtmlUl(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static IHtmlNode HtmlUl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlUl>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static IHtmlNode HtmlUl(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlUl>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlUl>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlUl>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("ul", setProps, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlUl>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ul", setProps, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlUl(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a virtual "ul" node
    /// </summary>
    public static Var<IVNode> HtmlUl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlUl>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("ul", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ul" node
    /// </summary>
    public static Var<IVNode> HtmlUl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlUl>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ul", buildProps, children);
    }
}
public static partial class HtmlUlExtensions
{
}