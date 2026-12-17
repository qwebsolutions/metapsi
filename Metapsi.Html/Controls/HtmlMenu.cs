using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML menu tag
/// </summary>
public partial class HtmlMenu
{

}
public static partial class HtmlMenuControl
{
    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenu(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenu>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenu(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenu(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenu>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMenu(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenu>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMenu>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menu", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMenu>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menu", setProps, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMenu>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menu", setProps, children);
    }

    /// <summary>
    /// Builds a "menu" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menu", children);
    }

    /// <summary>
    /// Builds a virtual "menu" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMenu>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("menu", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "menu" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMenu(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMenu>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("menu", buildProps, children);
    }
}
public static partial class HtmlMenuExtensions
{
}