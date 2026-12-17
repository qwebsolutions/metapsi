using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tr tag
/// </summary>
public partial class HtmlTr
{

}
public static partial class HtmlTrControl
{
    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTr>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTr(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTr>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTr(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTr>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTr>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTr>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tr", setProps, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTr>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tr", setProps, children);
    }

    /// <summary>
    /// Builds a "tr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tr", children);
    }

    /// <summary>
    /// Builds a virtual "tr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTr>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTr>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tr", buildProps, children);
    }
}
public static partial class HtmlTrExtensions
{
}