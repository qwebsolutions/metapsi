using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML kbd tag
/// </summary>
public partial class HtmlKbd
{

}
public static partial class HtmlKbdControl
{
    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlKbd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlKbd>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlKbd(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlKbd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlKbd>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlKbd(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlKbd>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlKbd>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlKbd>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("kbd", setProps, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlKbd>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("kbd", setProps, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a virtual "kbd" node
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlKbd>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("kbd", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "kbd" node
    /// </summary>
    public static Var<IVNode> HtmlKbd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlKbd>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("kbd", buildProps, children);
    }
}
public static partial class HtmlKbdExtensions
{
}