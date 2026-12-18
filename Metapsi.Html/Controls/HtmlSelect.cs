using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML select tag
/// </summary>
public partial class HtmlSelect
{

}
public static partial class HtmlSelectControl
{
    /// <summary>
    /// Builds a "select" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSelect(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSelect>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("select", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "select" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSelect(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("select", children);
    }

    /// <summary>
    /// Builds a "select" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSelect(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSelect>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("select", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "select" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSelect(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("select", children);
    }

    /// <summary>
    /// Builds a "select" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSelect>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("select", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "select" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSelect>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("select", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "select" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSelect>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("select", setProps, children);
    }

    /// <summary>
    /// Builds a "select" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("select", children);
    }

    /// <summary>
    /// Builds a "select" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSelect>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("select", setProps, children);
    }

    /// <summary>
    /// Builds a "select" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("select", children);
    }

    /// <summary>
    /// Builds a virtual "select" node
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSelect>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("select", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "select" node
    /// </summary>
    public static Var<IVNode> HtmlSelect(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSelect>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("select", buildProps, children);
    }
}
public static partial class HtmlSelectExtensions
{
}