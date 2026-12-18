using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML output tag
/// </summary>
public partial class HtmlOutput
{

}
public static partial class HtmlOutputControl
{
    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOutput(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOutput>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOutput(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOutput(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOutput>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOutput(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOutput>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOutput>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOutput>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("output", setProps, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOutput>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("output", setProps, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a virtual "output" node
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOutput>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("output", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "output" node
    /// </summary>
    public static Var<IVNode> HtmlOutput(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOutput>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("output", buildProps, children);
    }
}
public static partial class HtmlOutputExtensions
{
}