using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML input tag
/// </summary>
public partial class HtmlInput
{

}
public static partial class HtmlInputControl
{
    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static IHtmlNode HtmlInput(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlInput>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static IHtmlNode HtmlInput(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static IHtmlNode HtmlInput(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlInput>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static IHtmlNode HtmlInput(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlInput>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlInput>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlInput>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("input", setProps, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlInput>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("input", setProps, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlInput(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a virtual "input" node
    /// </summary>
    public static Var<IVNode> HtmlInput(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlInput>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("input", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "input" node
    /// </summary>
    public static Var<IVNode> HtmlInput(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlInput>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("input", buildProps, children);
    }
}
public static partial class HtmlInputExtensions
{
}