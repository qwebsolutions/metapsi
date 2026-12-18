using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML bdi tag
/// </summary>
public partial class HtmlBdi
{

}
public static partial class HtmlBdiControl
{
    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdi(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBdi>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdi(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdi(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBdi>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdi(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBdi>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBdi>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBdi>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("bdi", setProps, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBdi>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdi", setProps, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a virtual "bdi" node
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBdi>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("bdi", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "bdi" node
    /// </summary>
    public static Var<IVNode> HtmlBdi(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBdi>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdi", buildProps, children);
    }
}
public static partial class HtmlBdiExtensions
{
}