using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML style tag
/// </summary>
public partial class HtmlStyle
{

}
public static partial class HtmlStyleControl
{
    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlStyle>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("style", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("style", children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlStyle>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("style", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("style", children);
    }
}
public static partial class HtmlStyleExtensions
{
}