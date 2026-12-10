using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML body tag
/// </summary>
public partial class HtmlBody
{

}
public static partial class HtmlBodyControl
{
    /// <summary>
    /// Builds a "body" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBody(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBody>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("body", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "body" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBody(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("body", children);
    }

    /// <summary>
    /// Builds a "body" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBody(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBody>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("body", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "body" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBody(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("body", children);
    }
}
public static partial class HtmlBodyExtensions
{
}