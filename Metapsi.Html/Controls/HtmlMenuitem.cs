using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML menuitem tag
/// </summary>
public partial class HtmlMenuitem
{

}
public static partial class HtmlMenuitemControl
{
    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenuitem(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMenuitem>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenuitem(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenuitem(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMenuitem>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenuitem(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMenuitem>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMenuitem>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMenuitem>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("menuitem", setProps, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMenuitem>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menuitem", setProps, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a virtual "menuitem" node
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMenuitem>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("menuitem", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "menuitem" node
    /// </summary>
    public static Var<IVNode> HtmlMenuitem(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMenuitem>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menuitem", buildProps, children);
    }
}
public static partial class HtmlMenuitemExtensions
{
}