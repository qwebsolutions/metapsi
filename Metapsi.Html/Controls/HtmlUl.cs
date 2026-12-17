using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ul tag
/// </summary>
public partial class HtmlUl
{

}
public static partial class HtmlUlControl
{
    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlUl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlUl>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlUl(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlUl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlUl>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlUl(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlUl>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlUl>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ul", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlUl>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ul", setProps, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlUl>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ul", setProps, children);
    }

    /// <summary>
    /// Builds a "ul" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ul", children);
    }

    /// <summary>
    /// Builds a virtual "ul" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlUl>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ul", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ul" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlUl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlUl>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ul", buildProps, children);
    }
}
public static partial class HtmlUlExtensions
{
}