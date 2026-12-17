using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML menuitem tag
/// </summary>
public partial class HtmlMenuitem
{

}
public static partial class HtmlMenuitemControl
{
    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenuitem(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenuitem>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenuitem(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenuitem(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenuitem>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenuitem(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenuitem>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenuitem>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menuitem", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMenuitem>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menuitem", setProps, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMenuitem>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menuitem", setProps, children);
    }

    /// <summary>
    /// Builds a "menuitem" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menuitem", children);
    }

    /// <summary>
    /// Builds a virtual "menuitem" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMenuitem>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menuitem", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "menuitem" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenuitem(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMenuitem>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menuitem", buildProps, children);
    }
}
public static partial class HtmlMenuitemExtensions
{
}