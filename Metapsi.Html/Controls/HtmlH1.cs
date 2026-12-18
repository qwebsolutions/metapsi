using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h1 tag
/// </summary>
public partial class HtmlH1
{

}
public static partial class HtmlH1Control
{
    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH1(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH1>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH1(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH1(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlH1>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static IHtmlNode HtmlH1(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH1>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlH1>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH1>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("h1", setProps, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlH1>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h1", setProps, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlH1(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a virtual "h1" node
    /// </summary>
    public static Var<IVNode> HtmlH1(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH1>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("h1", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h1" node
    /// </summary>
    public static Var<IVNode> HtmlH1(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlH1>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("h1", buildProps, children);
    }
}
public static partial class HtmlH1Extensions
{
}