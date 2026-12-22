using Metapsi;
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
    public static IHtmlNode HtmlBase(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBase>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("base", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBase(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("base", children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBase(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBase>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("base", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "base" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBase(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("base", children);
    }
}
public static partial class HtmlBaseExtensions
{
}