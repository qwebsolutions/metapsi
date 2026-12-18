using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML form tag
/// </summary>
public partial class HtmlForm
{

}
public static partial class HtmlFormControl
{
    /// <summary>
    /// Builds a "form" HTML tag
    /// </summary>
    public static IHtmlNode HtmlForm(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlForm>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("form", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "form" HTML tag
    /// </summary>
    public static IHtmlNode HtmlForm(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("form", children);
    }

    /// <summary>
    /// Builds a "form" HTML tag
    /// </summary>
    public static IHtmlNode HtmlForm(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlForm>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("form", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "form" HTML tag
    /// </summary>
    public static IHtmlNode HtmlForm(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("form", children);
    }

    /// <summary>
    /// Builds a "form" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlForm>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("form", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "form" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlForm>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("form", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "form" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlForm>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("form", setProps, children);
    }

    /// <summary>
    /// Builds a "form" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("form", children);
    }

    /// <summary>
    /// Builds a "form" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlForm>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("form", setProps, children);
    }

    /// <summary>
    /// Builds a "form" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlForm(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("form", children);
    }

    /// <summary>
    /// Builds a virtual "form" node
    /// </summary>
    public static Var<IVNode> HtmlForm(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlForm>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("form", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "form" node
    /// </summary>
    public static Var<IVNode> HtmlForm(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlForm>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("form", buildProps, children);
    }
}
public static partial class HtmlFormExtensions
{
}