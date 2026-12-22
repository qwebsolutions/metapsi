using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML strong tag
/// </summary>
public partial class HtmlStrong
{

}
public static partial class HtmlStrongControl
{
    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStrong(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlStrong>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStrong(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStrong(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlStrong>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static IHtmlNode HtmlStrong(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlStrong>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlStrong>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlStrong>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("strong", setProps, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlStrong>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("strong", setProps, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a virtual "strong" node
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlStrong>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("strong", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "strong" node
    /// </summary>
    public static Var<IVNode> HtmlStrong(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlStrong>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("strong", buildProps, children);
    }
}
public static partial class HtmlStrongExtensions
{
}