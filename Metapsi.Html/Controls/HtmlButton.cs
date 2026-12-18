using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML button tag
/// </summary>
public partial class HtmlButton
{

}
public static partial class HtmlButtonControl
{
    /// <summary>
    /// Builds a "button" HTML tag
    /// </summary>
    public static IHtmlNode HtmlButton(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlButton>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("button", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "button" HTML tag
    /// </summary>
    public static IHtmlNode HtmlButton(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("button", children);
    }

    /// <summary>
    /// Builds a "button" HTML tag
    /// </summary>
    public static IHtmlNode HtmlButton(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlButton>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("button", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "button" HTML tag
    /// </summary>
    public static IHtmlNode HtmlButton(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("button", children);
    }

    /// <summary>
    /// Builds a "button" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlButton>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("button", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "button" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlButton>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("button", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "button" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlButton>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("button", setProps, children);
    }

    /// <summary>
    /// Builds a "button" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("button", children);
    }

    /// <summary>
    /// Builds a "button" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlButton>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("button", setProps, children);
    }

    /// <summary>
    /// Builds a "button" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlButton(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("button", children);
    }

    /// <summary>
    /// Builds a virtual "button" node
    /// </summary>
    public static Var<IVNode> HtmlButton(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlButton>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("button", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "button" node
    /// </summary>
    public static Var<IVNode> HtmlButton(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlButton>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("button", buildProps, children);
    }
}
public static partial class HtmlButtonExtensions
{
}