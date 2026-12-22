using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML nav tag
/// </summary>
public partial class HtmlNav
{

}
public static partial class HtmlNavControl
{
    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNav(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlNav>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNav(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNav(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlNav>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNav(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlNav>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlNav>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlNav>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("nav", setProps, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlNav>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("nav", setProps, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlNav(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a virtual "nav" node
    /// </summary>
    public static Var<IVNode> HtmlNav(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlNav>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("nav", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "nav" node
    /// </summary>
    public static Var<IVNode> HtmlNav(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlNav>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("nav", buildProps, children);
    }
}
public static partial class HtmlNavExtensions
{
}