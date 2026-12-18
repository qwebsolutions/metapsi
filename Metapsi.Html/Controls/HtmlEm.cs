using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML em tag
/// </summary>
public partial class HtmlEm
{

}
public static partial class HtmlEmControl
{
    /// <summary>
    /// Builds a "em" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEm(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlEm>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("em", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "em" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEm(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("em", children);
    }

    /// <summary>
    /// Builds a "em" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEm(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlEm>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("em", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "em" HTML tag
    /// </summary>
    public static IHtmlNode HtmlEm(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("em", children);
    }

    /// <summary>
    /// Builds a "em" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlEm>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("em", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "em" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlEm>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("em", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "em" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlEm>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("em", setProps, children);
    }

    /// <summary>
    /// Builds a "em" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("em", children);
    }

    /// <summary>
    /// Builds a "em" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlEm>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("em", setProps, children);
    }

    /// <summary>
    /// Builds a "em" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlEm(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("em", children);
    }

    /// <summary>
    /// Builds a virtual "em" node
    /// </summary>
    public static Var<IVNode> HtmlEm(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlEm>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("em", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "em" node
    /// </summary>
    public static Var<IVNode> HtmlEm(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlEm>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("em", buildProps, children);
    }
}
public static partial class HtmlEmExtensions
{
}