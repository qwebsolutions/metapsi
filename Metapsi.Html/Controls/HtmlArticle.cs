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
    public static Metapsi.Html.IHtmlNode HtmlArticle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlArticle>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlArticle(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlArticle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlArticle>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlArticle(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlArticle>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlArticle>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("article", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlArticle>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("article", setProps, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlArticle>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("article", setProps, children);
    }

    /// <summary>
    /// Builds a "article" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("article", children);
    }

    /// <summary>
    /// Builds a virtual "article" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlArticle>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("article", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "article" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlArticle(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlArticle>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("article", buildProps, children);
    }
}
public static partial class HtmlArticleExtensions
{
}