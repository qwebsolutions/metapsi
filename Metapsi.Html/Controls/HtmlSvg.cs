using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML svg tag
/// </summary>
public partial class HtmlSvg
{

}
public static partial class HtmlSvgControl
{
    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSvg(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSvg>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSvg(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSvg(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSvg>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSvg(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSvg>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSvg>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("svg", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSvg>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("svg", setProps, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSvg>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("svg", setProps, children);
    }

    /// <summary>
    /// Builds a "svg" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("svg", children);
    }

    /// <summary>
    /// Builds a virtual "svg" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSvg>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("svg", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "svg" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSvg(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSvg>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("svg", buildProps, children);
    }
}
public static partial class HtmlSvgExtensions
{
}