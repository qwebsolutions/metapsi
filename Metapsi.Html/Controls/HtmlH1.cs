using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h1 tag
/// </summary>
public partial class HtmlH1
{

}
public static partial class HtmlH1Control
{
    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH1(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH1>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH1(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH1(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH1>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH1(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH1>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH1>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h1", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH1>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h1", setProps, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH1>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h1", setProps, children);
    }

    /// <summary>
    /// Builds a "h1" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h1", children);
    }

    /// <summary>
    /// Builds a virtual "h1" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH1>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h1", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h1" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH1(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH1>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h1", buildProps, children);
    }
}
public static partial class HtmlH1Extensions
{
}