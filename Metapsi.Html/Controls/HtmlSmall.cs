using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML small tag
/// </summary>
public partial class HtmlSmall
{

}
public static partial class HtmlSmallControl
{
    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSmall(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSmall>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSmall(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSmall(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSmall>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSmall(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSmall>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSmall>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSmall>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("small", setProps, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSmall>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("small", setProps, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a virtual "small" node
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSmall>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("small", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "small" node
    /// </summary>
    public static Var<IVNode> HtmlSmall(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSmall>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("small", buildProps, children);
    }
}
public static partial class HtmlSmallExtensions
{
}