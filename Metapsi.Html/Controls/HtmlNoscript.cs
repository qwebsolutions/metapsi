using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML noscript tag
/// </summary>
public partial class HtmlNoscript
{

}
public static partial class HtmlNoscriptControl
{
    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNoscript(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlNoscript>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("noscript", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNoscript(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("noscript", children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNoscript(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlNoscript>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("noscript", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static IHtmlNode HtmlNoscript(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("noscript", children);
    }
}
public static partial class HtmlNoscriptExtensions
{
}