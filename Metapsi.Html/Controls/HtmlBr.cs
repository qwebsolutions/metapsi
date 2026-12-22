using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML br tag
/// </summary>
public partial class HtmlBr
{

}
public static partial class HtmlBrControl
{
    /// <summary>
    /// Builds a "br" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBr>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("br", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "br" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBr(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("br", children);
    }

    /// <summary>
    /// Builds a "br" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBr>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("br", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "br" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBr(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("br", children);
    }

    /// <summary>
    /// Builds a "br" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBr>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("br", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "br" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBr>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("br", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "br" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBr>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("br", setProps, children);
    }

    /// <summary>
    /// Builds a "br" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("br", children);
    }

    /// <summary>
    /// Builds a "br" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBr>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("br", setProps, children);
    }

    /// <summary>
    /// Builds a "br" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBr(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("br", children);
    }

    /// <summary>
    /// Builds a virtual "br" node
    /// </summary>
    public static Var<IVNode> HtmlBr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBr>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("br", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "br" node
    /// </summary>
    public static Var<IVNode> HtmlBr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBr>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("br", buildProps, children);
    }
}
public static partial class HtmlBrExtensions
{
}