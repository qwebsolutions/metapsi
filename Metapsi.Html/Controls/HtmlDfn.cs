using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dfn tag
/// </summary>
public partial class HtmlDfn
{

}
public static partial class HtmlDfnControl
{
    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDfn(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDfn>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDfn(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDfn(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDfn>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDfn(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDfn>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDfn>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDfn>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("dfn", setProps, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDfn>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dfn", setProps, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a virtual "dfn" node
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDfn>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("dfn", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dfn" node
    /// </summary>
    public static Var<IVNode> HtmlDfn(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDfn>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dfn", buildProps, children);
    }
}
public static partial class HtmlDfnExtensions
{
}