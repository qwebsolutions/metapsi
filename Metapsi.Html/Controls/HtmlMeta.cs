using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML meta tag
/// </summary>
public partial class HtmlMeta
{

}
public static partial class HtmlMetaControl
{
    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeta(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMeta>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("meta", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeta(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("meta", children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeta(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMeta>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("meta", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeta(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("meta", children);
    }
}
public static partial class HtmlMetaExtensions
{
}