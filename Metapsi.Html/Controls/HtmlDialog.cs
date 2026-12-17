using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dialog tag
/// </summary>
public partial class HtmlDialog
{

}
public static partial class HtmlDialogControl
{
    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDialog(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDialog>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDialog(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDialog(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDialog>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDialog(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDialog>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDialog>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDialog>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dialog", setProps, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDialog>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dialog", setProps, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a virtual "dialog" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDialog>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dialog", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dialog" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDialog(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDialog>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dialog", buildProps, children);
    }
}
public static partial class HtmlDialogExtensions
{
}