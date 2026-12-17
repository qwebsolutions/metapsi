using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML script tag
/// </summary>
public partial class HtmlScript
{

}
public static partial class HtmlScriptControl
{
    /// <summary>
    /// Builds a "script" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlScript(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlScript>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("script", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "script" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlScript(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("script", children);
    }

    /// <summary>
    /// Builds a "script" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlScript(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlScript>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("script", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "script" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlScript(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("script", children);
    }

    /// <summary>
    /// The src attribute of the script tag
    /// </summary>
    public static void SetSrc<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> src) where T: HtmlScript
    {
        b.SetAttribute("src", src);
    }

    /// <summary>
    /// The src attribute of the script tag
    /// </summary>
    public static void SetSrc<T>(this Metapsi.IAttributesBuilder<T> b, string src) where T: HtmlScript
    {
        b.SetAttribute("src", src);
    }

    /// <summary>
    /// The type attribute of the script tag
    /// </summary>
    public static void SetType<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> type) where T: HtmlScript
    {
        b.SetAttribute("type", type);
    }

    /// <summary>
    /// The type attribute of the script tag
    /// </summary>
    public static void SetType<T>(this Metapsi.IAttributesBuilder<T> b, string type) where T: HtmlScript
    {
        b.SetAttribute("type", type);
    }
}
public static partial class HtmlScriptExtensions
{
}