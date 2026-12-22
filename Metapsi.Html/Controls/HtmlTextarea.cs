using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML textarea tag
/// </summary>
public partial class HtmlTextarea
{

}
public static partial class HtmlTextareaControl
{
    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTextarea(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTextarea>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTextarea(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTextarea(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTextarea>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTextarea(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTextarea>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTextarea>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTextarea>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("textarea", setProps, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTextarea>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("textarea", setProps, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a virtual "textarea" node
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTextarea>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("textarea", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "textarea" node
    /// </summary>
    public static Var<IVNode> HtmlTextarea(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTextarea>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("textarea", buildProps, children);
    }
}
public static partial class HtmlTextareaExtensions
{
}