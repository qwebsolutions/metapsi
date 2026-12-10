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
    public static Metapsi.Html.IHtmlNode HtmlNoscript(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNoscript>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("noscript", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNoscript(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("noscript", children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNoscript(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNoscript>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("noscript", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "noscript" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNoscript(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("noscript", children);
    }
}
public static partial class HtmlNoscriptExtensions
{
}