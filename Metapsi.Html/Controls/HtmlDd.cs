using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dd tag
/// </summary>
public partial class HtmlDd
{

}
public static partial class HtmlDdControl
{
    /// <summary>
    /// Builds a "dd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDd>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("dd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDd(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("dd", children);
    }

    /// <summary>
    /// Builds a "dd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDd(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDd>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dd" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDd(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dd", children);
    }

    /// <summary>
    /// Builds a "dd" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDd>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("dd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dd" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDd>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDd>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("dd", setProps, children);
    }

    /// <summary>
    /// Builds a "dd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("dd", children);
    }

    /// <summary>
    /// Builds a "dd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDd>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dd", setProps, children);
    }

    /// <summary>
    /// Builds a "dd" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDd(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dd", children);
    }

    /// <summary>
    /// Builds a virtual "dd" node
    /// </summary>
    public static Var<IVNode> HtmlDd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDd>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("dd", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dd" node
    /// </summary>
    public static Var<IVNode> HtmlDd(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDd>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dd", buildProps, children);
    }
}
public static partial class HtmlDdExtensions
{
}