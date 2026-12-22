using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML del tag
/// </summary>
public partial class HtmlDel
{

}
public static partial class HtmlDelControl
{
    /// <summary>
    /// Builds a "del" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDel(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDel>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("del", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "del" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDel(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("del", children);
    }

    /// <summary>
    /// Builds a "del" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDel(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDel>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("del", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "del" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDel(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("del", children);
    }

    /// <summary>
    /// Builds a "del" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDel>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("del", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "del" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDel>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("del", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "del" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDel>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("del", setProps, children);
    }

    /// <summary>
    /// Builds a "del" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("del", children);
    }

    /// <summary>
    /// Builds a "del" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDel>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("del", setProps, children);
    }

    /// <summary>
    /// Builds a "del" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDel(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("del", children);
    }

    /// <summary>
    /// Builds a virtual "del" node
    /// </summary>
    public static Var<IVNode> HtmlDel(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDel>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("del", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "del" node
    /// </summary>
    public static Var<IVNode> HtmlDel(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDel>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("del", buildProps, children);
    }
}
public static partial class HtmlDelExtensions
{
}