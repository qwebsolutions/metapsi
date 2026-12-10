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
    public static Metapsi.Html.IHtmlNode HtmlMeta(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeta>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("meta", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeta(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("meta", children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeta(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeta>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("meta", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meta" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeta(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("meta", children);
    }
}
public static partial class HtmlMetaExtensions
{
}