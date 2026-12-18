using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tbody tag
/// </summary>
public partial class HtmlTbody
{

}
public static partial class HtmlTbodyControl
{
    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTbody(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTbody>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTbody(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTbody(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTbody>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTbody(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTbody>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTbody>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTbody>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("tbody", setProps, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTbody>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tbody", setProps, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a virtual "tbody" node
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTbody>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("tbody", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tbody" node
    /// </summary>
    public static Var<IVNode> HtmlTbody(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTbody>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tbody", buildProps, children);
    }
}
public static partial class HtmlTbodyExtensions
{
}