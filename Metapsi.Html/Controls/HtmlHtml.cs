using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML html tag
/// </summary>
public partial class HtmlHtml
{

}
public static partial class HtmlHtmlControl
{
    /// <summary>
    /// Builds a "html" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHtml(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHtml>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("html", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "html" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHtml(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("html", children);
    }

    /// <summary>
    /// Builds a "html" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHtml(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHtml>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("html", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "html" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHtml(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("html", children);
    }
}
public static partial class HtmlHtmlExtensions
{
}