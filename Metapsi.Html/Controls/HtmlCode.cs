using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML code tag
/// </summary>
public partial class HtmlCode
{

}
public static partial class HtmlCodeControl
{
    /// <summary>
    /// Builds a "code" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCode(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCode>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("code", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "code" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCode(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("code", children);
    }

    /// <summary>
    /// Builds a "code" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCode(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCode>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("code", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "code" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCode(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("code", children);
    }

    /// <summary>
    /// Builds a "code" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCode>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("code", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "code" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCode>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("code", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "code" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCode>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("code", setProps, children);
    }

    /// <summary>
    /// Builds a "code" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("code", children);
    }

    /// <summary>
    /// Builds a "code" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCode>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("code", setProps, children);
    }

    /// <summary>
    /// Builds a "code" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCode(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("code", children);
    }

    /// <summary>
    /// Builds a virtual "code" node
    /// </summary>
    public static Var<IVNode> HtmlCode(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCode>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("code", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "code" node
    /// </summary>
    public static Var<IVNode> HtmlCode(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCode>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("code", buildProps, children);
    }
}
public static partial class HtmlCodeExtensions
{
}