using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML section tag
/// </summary>
public partial class HtmlSection
{

}
public static partial class HtmlSectionControl
{
    /// <summary>
    /// Builds a "section" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSection(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSection>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("section", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "section" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSection(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("section", children);
    }

    /// <summary>
    /// Builds a "section" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSection(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSection>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("section", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "section" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSection(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("section", children);
    }

    /// <summary>
    /// Builds a "section" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSection>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("section", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "section" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSection>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("section", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "section" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSection>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("section", setProps, children);
    }

    /// <summary>
    /// Builds a "section" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("section", children);
    }

    /// <summary>
    /// Builds a "section" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSection>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("section", setProps, children);
    }

    /// <summary>
    /// Builds a "section" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSection(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("section", children);
    }

    /// <summary>
    /// Builds a virtual "section" node
    /// </summary>
    public static Var<IVNode> HtmlSection(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSection>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("section", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "section" node
    /// </summary>
    public static Var<IVNode> HtmlSection(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSection>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("section", buildProps, children);
    }
}
public static partial class HtmlSectionExtensions
{
}