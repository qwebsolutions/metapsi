using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML i tag
/// </summary>
public partial class HtmlI
{

}
public static partial class HtmlIControl
{
    /// <summary>
    /// Builds a "i" HTML tag
    /// </summary>
    public static IHtmlNode HtmlI(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlI>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("i", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "i" HTML tag
    /// </summary>
    public static IHtmlNode HtmlI(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("i", children);
    }

    /// <summary>
    /// Builds a "i" HTML tag
    /// </summary>
    public static IHtmlNode HtmlI(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlI>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("i", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "i" HTML tag
    /// </summary>
    public static IHtmlNode HtmlI(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("i", children);
    }

    /// <summary>
    /// Builds a "i" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlI>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("i", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "i" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlI>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("i", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "i" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlI>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("i", setProps, children);
    }

    /// <summary>
    /// Builds a "i" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("i", children);
    }

    /// <summary>
    /// Builds a "i" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlI>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("i", setProps, children);
    }

    /// <summary>
    /// Builds a "i" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlI(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("i", children);
    }

    /// <summary>
    /// Builds a virtual "i" node
    /// </summary>
    public static Var<IVNode> HtmlI(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlI>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("i", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "i" node
    /// </summary>
    public static Var<IVNode> HtmlI(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlI>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("i", buildProps, children);
    }
}
public static partial class HtmlIExtensions
{
}