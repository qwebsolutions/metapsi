using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML hgroup tag
/// </summary>
public partial class HtmlHgroup
{

}
public static partial class HtmlHgroupControl
{
    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHgroup>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHgroup(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHgroup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHgroup>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHgroup(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHgroup>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHgroup>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHgroup>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("hgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHgroup>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a virtual "hgroup" node
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHgroup>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("hgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "hgroup" node
    /// </summary>
    public static Var<IVNode> HtmlHgroup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHgroup>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hgroup", buildProps, children);
    }
}
public static partial class HtmlHgroupExtensions
{
}