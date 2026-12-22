using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML li tag
/// </summary>
public partial class HtmlLi
{

}
public static partial class HtmlLiControl
{
    /// <summary>
    /// Builds a "li" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLi(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLi>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("li", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "li" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLi(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("li", children);
    }

    /// <summary>
    /// Builds a "li" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLi(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlLi>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("li", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "li" HTML tag
    /// </summary>
    public static IHtmlNode HtmlLi(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("li", children);
    }

    /// <summary>
    /// Builds a "li" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLi>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("li", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "li" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlLi>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("li", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "li" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLi>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("li", setProps, children);
    }

    /// <summary>
    /// Builds a "li" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("li", children);
    }

    /// <summary>
    /// Builds a "li" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlLi>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("li", setProps, children);
    }

    /// <summary>
    /// Builds a "li" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlLi(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("li", children);
    }

    /// <summary>
    /// Builds a virtual "li" node
    /// </summary>
    public static Var<IVNode> HtmlLi(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLi>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("li", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "li" node
    /// </summary>
    public static Var<IVNode> HtmlLi(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlLi>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("li", buildProps, children);
    }
}
public static partial class HtmlLiExtensions
{
}