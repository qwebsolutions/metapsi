using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML nav tag
/// </summary>
public partial class HtmlNav
{

}
public static partial class HtmlNavControl
{
    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNav(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNav>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNav(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNav(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNav>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlNav(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNav>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlNav>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("nav", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlNav>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("nav", setProps, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlNav>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("nav", setProps, children);
    }

    /// <summary>
    /// Builds a "nav" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("nav", children);
    }

    /// <summary>
    /// Builds a virtual "nav" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlNav>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("nav", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "nav" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlNav(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlNav>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("nav", buildProps, children);
    }
}
public static partial class HtmlNavExtensions
{
}