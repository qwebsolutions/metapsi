using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML title tag
/// </summary>
public partial class HtmlTitle
{

}
public static partial class HtmlTitleControl
{
    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTitle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTitle>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("title", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTitle(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("title", children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTitle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTitle>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("title", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTitle(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("title", children);
    }
}
public static partial class HtmlTitleExtensions
{
}