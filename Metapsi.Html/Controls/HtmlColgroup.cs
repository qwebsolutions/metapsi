using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML colgroup tag
/// </summary>
public partial class HtmlColgroup
{

}
public static partial class HtmlColgroupControl
{
    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlColgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlColgroup>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlColgroup(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlColgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlColgroup>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlColgroup(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlColgroup>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlColgroup>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlColgroup>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("colgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlColgroup>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("colgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a virtual "colgroup" node
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlColgroup>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("colgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "colgroup" node
    /// </summary>
    public static Var<IVNode> HtmlColgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlColgroup>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("colgroup", buildProps, children);
    }
}
public static partial class HtmlColgroupExtensions
{
}