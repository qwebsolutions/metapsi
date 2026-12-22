using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML embed tag
/// </summary>
public partial class HtmlEmbed
{

}
public static partial class HtmlEmbedControl
{
    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEmbed(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlEmbed>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEmbed(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEmbed(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlEmbed>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEmbed(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlEmbed>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlEmbed>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlEmbed>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("embed", setProps, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlEmbed>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("embed", setProps, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a virtual "embed" node
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlEmbed>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("embed", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "embed" node
    /// </summary>
    public static Var<IVNode> HtmlEmbed(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlEmbed>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("embed", buildProps, children);
    }
}
public static partial class HtmlEmbedExtensions
{
}