using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML datalist tag
/// </summary>
public partial class HtmlDatalist
{

}
public static partial class HtmlDatalistControl
{
    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDatalist(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDatalist>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDatalist(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDatalist(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDatalist>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDatalist(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDatalist>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDatalist>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDatalist>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("datalist", setProps, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDatalist>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("datalist", setProps, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a virtual "datalist" node
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDatalist>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("datalist", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "datalist" node
    /// </summary>
    public static Var<IVNode> HtmlDatalist(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDatalist>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("datalist", buildProps, children);
    }
}
public static partial class HtmlDatalistExtensions
{
}