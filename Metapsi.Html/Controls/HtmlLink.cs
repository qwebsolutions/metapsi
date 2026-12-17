using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML link tag
/// </summary>
public partial class HtmlLink
{

}
public static partial class HtmlLinkControl
{
    /// <summary>
    /// Builds a "link" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLink(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLink>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("link", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "link" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLink(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("link", children);
    }

    /// <summary>
    /// Builds a "link" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLink(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLink>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("link", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "link" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLink(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("link", children);
    }

    /// <summary>
    /// The href attribute of the link tag
    /// </summary>
    public static void SetHref<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> href) where T: HtmlLink
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The href attribute of the link tag
    /// </summary>
    public static void SetHref<T>(this Metapsi.IAttributesBuilder<T> b, string href) where T: HtmlLink
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The rel attribute of the link tag
    /// </summary>
    public static void SetRel<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> rel) where T: HtmlLink
    {
        b.SetAttribute("rel", rel);
    }

    /// <summary>
    /// The rel attribute of the link tag
    /// </summary>
    public static void SetRel<T>(this Metapsi.IAttributesBuilder<T> b, string rel) where T: HtmlLink
    {
        b.SetAttribute("rel", rel);
    }
}
public static partial class HtmlLinkExtensions
{
}