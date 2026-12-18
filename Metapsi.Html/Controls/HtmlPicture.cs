using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML picture tag
/// </summary>
public partial class HtmlPicture
{

}
public static partial class HtmlPictureControl
{
    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPicture(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlPicture>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPicture(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPicture(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlPicture>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static IHtmlNode HtmlPicture(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlPicture>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlPicture>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlPicture>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("picture", setProps, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlPicture>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("picture", setProps, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a virtual "picture" node
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlPicture>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("picture", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "picture" node
    /// </summary>
    public static Var<IVNode> HtmlPicture(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlPicture>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("picture", buildProps, children);
    }
}
public static partial class HtmlPictureExtensions
{
}