using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML base tag
/// </summary>
public partial class HtmlBase
{

}
public static partial class HtmlBaseControl
{
    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBase(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBase>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("base", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBase(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("base", children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBase(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBase>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("base", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBase(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("base", children);
    }
}
public static partial class HtmlBaseExtensions
{
}