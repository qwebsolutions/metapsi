using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rb tag
/// </summary>
public partial class HtmlRb
{

}
public static partial class HtmlRbControl
{
    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRb(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRb>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRb(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRb(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRb>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRb(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRb>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRb>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRb>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("rb", setProps, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRb>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rb", setProps, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRb(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a virtual "rb" node
    /// </summary>
    public static Var<IVNode> HtmlRb(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRb>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("rb", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rb" node
    /// </summary>
    public static Var<IVNode> HtmlRb(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRb>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rb", buildProps, children);
    }
}
public static partial class HtmlRbExtensions
{
}