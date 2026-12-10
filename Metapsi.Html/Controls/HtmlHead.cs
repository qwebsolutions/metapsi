using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML head tag
/// </summary>
public partial class HtmlHead
{

}
public static partial class HtmlHeadControl
{
    /// <summary>
    /// Builds a "head" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHead(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHead>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("head", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "head" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHead(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("head", children);
    }

    /// <summary>
    /// Builds a "head" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHead(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHead>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("head", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "head" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHead(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("head", children);
    }
}
public static partial class HtmlHeadExtensions
{
}