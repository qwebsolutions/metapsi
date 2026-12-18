using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML article tag
/// </summary>
public partial class HtmlArticle
{

}
public static partial class HtmlArticleControl
{
    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArticle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlArticle>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArticle(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArticle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlArticle>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArticle(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlArticle>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlArticle>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlArticle>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("article", setProps, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlArticle>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("article", setProps, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a virtual "article" node
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlArticle>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("article", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "article" node
    /// </summary>
    public static Var<IVNode> HtmlArticle(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlArticle>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("article", buildProps, children);
    }
}
public static partial class HtmlArticleExtensions
{
}