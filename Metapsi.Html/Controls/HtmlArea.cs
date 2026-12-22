using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML area tag
/// </summary>
public partial class HtmlArea
{

}
public static partial class HtmlAreaControl
{
    /// <summary>
    /// Builds a "area" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArea(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlArea>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("area", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "area" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArea(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("area", children);
    }

    /// <summary>
    /// Builds a "area" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArea(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlArea>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("area", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "area" HTML tag
    /// </summary>
    public static IHtmlNode HtmlArea(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("area", children);
    }

    /// <summary>
    /// Builds a "area" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlArea>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("area", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "area" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlArea>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("area", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "area" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlArea>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("area", setProps, children);
    }

    /// <summary>
    /// Builds a "area" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("area", children);
    }

    /// <summary>
    /// Builds a "area" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlArea>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("area", setProps, children);
    }

    /// <summary>
    /// Builds a "area" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlArea(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("area", children);
    }

    /// <summary>
    /// Builds a virtual "area" node
    /// </summary>
    public static Var<IVNode> HtmlArea(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlArea>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("area", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "area" node
    /// </summary>
    public static Var<IVNode> HtmlArea(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlArea>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("area", buildProps, children);
    }
}
public static partial class HtmlAreaExtensions
{
}