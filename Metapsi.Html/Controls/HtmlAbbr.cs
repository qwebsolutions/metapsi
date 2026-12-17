using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML abbr tag
/// </summary>
public partial class HtmlAbbr
{

}
public static partial class HtmlAbbrControl
{
    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAbbr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAbbr>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAbbr(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAbbr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAbbr>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAbbr(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAbbr>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAbbr>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("abbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAbbr>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("abbr", setProps, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAbbr>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("abbr", setProps, children);
    }

    /// <summary>
    /// Builds a "abbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("abbr", children);
    }

    /// <summary>
    /// Builds a virtual "abbr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAbbr>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("abbr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "abbr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAbbr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAbbr>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("abbr", buildProps, children);
    }
}
public static partial class HtmlAbbrExtensions
{
}