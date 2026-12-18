using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML q tag
/// </summary>
public partial class HtmlQ
{

}
public static partial class HtmlQControl
{
    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static IHtmlNode HtmlQ(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlQ>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static IHtmlNode HtmlQ(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static IHtmlNode HtmlQ(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlQ>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static IHtmlNode HtmlQ(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlQ>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlQ>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlQ>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("q", setProps, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlQ>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("q", setProps, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlQ(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a virtual "q" node
    /// </summary>
    public static Var<IVNode> HtmlQ(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlQ>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("q", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "q" node
    /// </summary>
    public static Var<IVNode> HtmlQ(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlQ>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("q", buildProps, children);
    }
}
public static partial class HtmlQExtensions
{
}