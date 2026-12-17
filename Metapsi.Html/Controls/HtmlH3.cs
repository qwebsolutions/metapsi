using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h3 tag
/// </summary>
public partial class HtmlH3
{

}
public static partial class HtmlH3Control
{
    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH3(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH3>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH3(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH3(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH3>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH3(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH3>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH3>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h3", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH3>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h3", setProps, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH3>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h3", setProps, children);
    }

    /// <summary>
    /// Builds a "h3" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h3", children);
    }

    /// <summary>
    /// Builds a virtual "h3" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH3>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h3", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h3" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH3(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH3>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h3", buildProps, children);
    }
}
public static partial class HtmlH3Extensions
{
}