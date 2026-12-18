using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML source tag
/// </summary>
public partial class HtmlSource
{

}
public static partial class HtmlSourceControl
{
    /// <summary>
    /// Builds a "source" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSource(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSource>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("source", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "source" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSource(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("source", children);
    }

    /// <summary>
    /// Builds a "source" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSource(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSource>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("source", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "source" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSource(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("source", children);
    }

    /// <summary>
    /// Builds a "source" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSource>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("source", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "source" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSource>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("source", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "source" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSource>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("source", setProps, children);
    }

    /// <summary>
    /// Builds a "source" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("source", children);
    }

    /// <summary>
    /// Builds a "source" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSource>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("source", setProps, children);
    }

    /// <summary>
    /// Builds a "source" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSource(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("source", children);
    }

    /// <summary>
    /// Builds a virtual "source" node
    /// </summary>
    public static Var<IVNode> HtmlSource(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSource>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("source", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "source" node
    /// </summary>
    public static Var<IVNode> HtmlSource(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSource>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("source", buildProps, children);
    }
}
public static partial class HtmlSourceExtensions
{
}