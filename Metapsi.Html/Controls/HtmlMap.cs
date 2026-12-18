using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML map tag
/// </summary>
public partial class HtmlMap
{

}
public static partial class HtmlMapControl
{
    /// <summary>
    /// Builds a "map" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMap(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMap>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("map", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "map" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMap(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("map", children);
    }

    /// <summary>
    /// Builds a "map" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMap(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMap>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("map", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "map" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMap(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("map", children);
    }

    /// <summary>
    /// Builds a "map" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMap>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("map", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "map" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMap>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("map", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "map" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMap>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("map", setProps, children);
    }

    /// <summary>
    /// Builds a "map" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("map", children);
    }

    /// <summary>
    /// Builds a "map" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMap>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("map", setProps, children);
    }

    /// <summary>
    /// Builds a "map" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMap(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("map", children);
    }

    /// <summary>
    /// Builds a virtual "map" node
    /// </summary>
    public static Var<IVNode> HtmlMap(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMap>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("map", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "map" node
    /// </summary>
    public static Var<IVNode> HtmlMap(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMap>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("map", buildProps, children);
    }
}
public static partial class HtmlMapExtensions
{
}