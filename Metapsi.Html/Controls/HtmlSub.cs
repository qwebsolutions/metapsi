using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML sub tag
/// </summary>
public partial class HtmlSub
{

}
public static partial class HtmlSubControl
{
    /// <summary>
    /// Builds a "sub" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSub(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSub>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("sub", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sub" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSub(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("sub", children);
    }

    /// <summary>
    /// Builds a "sub" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSub(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSub>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("sub", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sub" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSub(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("sub", children);
    }

    /// <summary>
    /// Builds a "sub" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSub>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("sub", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sub" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSub>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sub", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sub" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSub>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("sub", setProps, children);
    }

    /// <summary>
    /// Builds a "sub" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("sub", children);
    }

    /// <summary>
    /// Builds a "sub" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSub>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sub", setProps, children);
    }

    /// <summary>
    /// Builds a "sub" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSub(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sub", children);
    }

    /// <summary>
    /// Builds a virtual "sub" node
    /// </summary>
    public static Var<IVNode> HtmlSub(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSub>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("sub", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "sub" node
    /// </summary>
    public static Var<IVNode> HtmlSub(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSub>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sub", buildProps, children);
    }
}
public static partial class HtmlSubExtensions
{
}