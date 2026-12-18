using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML aside tag
/// </summary>
public partial class HtmlAside
{

}
public static partial class HtmlAsideControl
{
    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAside(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAside>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAside(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAside(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAside>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAside(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAside>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAside>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAside>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("aside", setProps, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAside>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("aside", setProps, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAside(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a virtual "aside" node
    /// </summary>
    public static Var<IVNode> HtmlAside(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAside>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("aside", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "aside" node
    /// </summary>
    public static Var<IVNode> HtmlAside(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAside>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("aside", buildProps, children);
    }
}
public static partial class HtmlAsideExtensions
{
}