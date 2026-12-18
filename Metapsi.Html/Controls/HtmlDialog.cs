using Metapsi;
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
    public static IHtmlNode HtmlDialog(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDialog>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDialog(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDialog(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDialog>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDialog(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDialog>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDialog>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dialog", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDialog>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("dialog", setProps, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDialog>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dialog", setProps, children);
    }

    /// <summary>
    /// Builds a "dialog" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dialog", children);
    }

    /// <summary>
    /// Builds a virtual "dialog" node
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDialog>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("dialog", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dialog" node
    /// </summary>
    public static Var<IVNode> HtmlDialog(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDialog>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dialog", buildProps, children);
    }
}
public static partial class HtmlDialogExtensions
{
}