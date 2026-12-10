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
    public static Metapsi.Html.IHtmlNode HtmlStyle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStyle>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("style", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStyle(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("style", children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStyle(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStyle>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("style", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "style" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStyle(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("style", children);
    }
}
public static partial class HtmlStyleExtensions
{
}