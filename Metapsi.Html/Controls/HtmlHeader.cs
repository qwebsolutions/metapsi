using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML header tag
/// </summary>
public partial class HtmlHeader
{

}
public static partial class HtmlHeaderControl
{
    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHeader(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHeader>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHeader(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHeader(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHeader>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHeader(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHeader>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHeader>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("header", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHeader>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("header", setProps, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHeader>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("header", setProps, children);
    }

    /// <summary>
    /// Builds a "header" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("header", children);
    }

    /// <summary>
    /// Builds a virtual "header" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHeader>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("header", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "header" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHeader(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHeader>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("header", buildProps, children);
    }
}
public static partial class HtmlHeaderExtensions
{
}