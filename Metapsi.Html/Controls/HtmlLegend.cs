using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML legend tag
/// </summary>
public partial class HtmlLegend
{

}
public static partial class HtmlLegendControl
{
    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLegend(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLegend>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLegend(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLegend(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLegend>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlLegend(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLegend>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlLegend>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("legend", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlLegend>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("legend", setProps, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlLegend>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("legend", setProps, children);
    }

    /// <summary>
    /// Builds a "legend" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("legend", children);
    }

    /// <summary>
    /// Builds a virtual "legend" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlLegend>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("legend", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "legend" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlLegend(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlLegend>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("legend", buildProps, children);
    }
}
public static partial class HtmlLegendExtensions
{
}