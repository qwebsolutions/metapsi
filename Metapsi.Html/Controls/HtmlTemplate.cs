using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML template tag
/// </summary>
public partial class HtmlTemplate
{

}
public static partial class HtmlTemplateControl
{
    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTemplate(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTemplate>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTemplate(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTemplate(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTemplate>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTemplate(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTemplate>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTemplate>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTemplate>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("template", setProps, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTemplate>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("template", setProps, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a virtual "template" node
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTemplate>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("template", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "template" node
    /// </summary>
    public static Var<IVNode> HtmlTemplate(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTemplate>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("template", buildProps, children);
    }
}
public static partial class HtmlTemplateExtensions
{
}