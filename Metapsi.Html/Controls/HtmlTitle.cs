using Metapsi;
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
    public static IHtmlNode HtmlTitle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTitle>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("title", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTitle(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("title", children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTitle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTitle>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("title", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "title" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTitle(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("title", children);
    }
}
public static partial class HtmlTitleExtensions
{
}