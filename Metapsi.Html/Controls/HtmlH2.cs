using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h2 tag
/// </summary>
public partial class HtmlH2
{

}
public static partial class HtmlH2Control
{
    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH2(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH2>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH2(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH2(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH2>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH2(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH2>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH2>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h2", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH2>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h2", setProps, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH2>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h2", setProps, children);
    }

    /// <summary>
    /// Builds a "h2" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h2", children);
    }

    /// <summary>
    /// Builds a virtual "h2" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH2>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h2", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h2" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH2(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH2>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h2", buildProps, children);
    }
}
public static partial class HtmlH2Extensions
{
}