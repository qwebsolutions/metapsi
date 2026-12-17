using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML summary tag
/// </summary>
public partial class HtmlSummary
{

}
public static partial class HtmlSummaryControl
{
    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSummary(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSummary>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSummary(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSummary(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSummary>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSummary(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSummary>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSummary>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("summary", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSummary>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("summary", setProps, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSummary>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("summary", setProps, children);
    }

    /// <summary>
    /// Builds a "summary" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("summary", children);
    }

    /// <summary>
    /// Builds a virtual "summary" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSummary>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("summary", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "summary" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSummary(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSummary>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("summary", buildProps, children);
    }
}
public static partial class HtmlSummaryExtensions
{
}