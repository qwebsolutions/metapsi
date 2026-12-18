using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML blockquote tag
/// </summary>
public partial class HtmlBlockquote
{

}
public static partial class HtmlBlockquoteControl
{
    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBlockquote(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBlockquote>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBlockquote(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBlockquote(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBlockquote>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBlockquote(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBlockquote>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBlockquote>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBlockquote>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("blockquote", setProps, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBlockquote>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("blockquote", setProps, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a virtual "blockquote" node
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBlockquote>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("blockquote", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "blockquote" node
    /// </summary>
    public static Var<IVNode> HtmlBlockquote(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBlockquote>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("blockquote", buildProps, children);
    }
}
public static partial class HtmlBlockquoteExtensions
{
}