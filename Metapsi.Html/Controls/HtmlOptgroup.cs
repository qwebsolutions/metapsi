using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML optgroup tag
/// </summary>
public partial class HtmlOptgroup
{

}
public static partial class HtmlOptgroupControl
{
    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOptgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOptgroup>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOptgroup(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOptgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOptgroup>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOptgroup(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOptgroup>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOptgroup>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOptgroup>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("optgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOptgroup>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("optgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a virtual "optgroup" node
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOptgroup>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("optgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "optgroup" node
    /// </summary>
    public static Var<IVNode> HtmlOptgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOptgroup>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("optgroup", buildProps, children);
    }
}
public static partial class HtmlOptgroupExtensions
{
}