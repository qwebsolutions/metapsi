using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h4 tag
/// </summary>
public partial class HtmlH4
{

}
public static partial class HtmlH4Control
{
    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH4(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH4>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH4(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH4(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH4>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH4(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH4>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH4>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h4", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH4>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h4", setProps, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH4>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h4", setProps, children);
    }

    /// <summary>
    /// Builds a "h4" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h4", children);
    }

    /// <summary>
    /// Builds a virtual "h4" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH4>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h4", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h4" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH4(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH4>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h4", buildProps, children);
    }
}
public static partial class HtmlH4Extensions
{
}