using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML menu tag
/// </summary>
public partial class HtmlMenu
{

}
public static partial class HtmlMenuControl
{
    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenu(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMenu>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenu(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenu(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMenu>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMenu(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMenu>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMenu>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMenu>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("menu", setProps, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMenu>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menu", setProps, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a virtual "menu" node
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMenu>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("menu", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "menu" node
    /// </summary>
    public static Var<IVNode> HtmlMenu(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMenu>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("menu", buildProps, children);
    }
}
public static partial class HtmlMenuExtensions
{
}