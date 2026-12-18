using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML param tag
/// </summary>
public partial class HtmlParam
{

}
public static partial class HtmlParamControl
{
    /// <summary>
    /// Builds a "param" HTML tag
    /// </summary>
    public static IHtmlNode HtmlParam(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlParam>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("param", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "param" HTML tag
    /// </summary>
    public static IHtmlNode HtmlParam(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("param", children);
    }

    /// <summary>
    /// Builds a "param" HTML tag
    /// </summary>
    public static IHtmlNode HtmlParam(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlParam>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("param", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "param" HTML tag
    /// </summary>
    public static IHtmlNode HtmlParam(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("param", children);
    }

    /// <summary>
    /// Builds a "param" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlParam>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("param", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "param" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlParam>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("param", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "param" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlParam>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("param", setProps, children);
    }

    /// <summary>
    /// Builds a "param" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("param", children);
    }

    /// <summary>
    /// Builds a "param" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlParam>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("param", setProps, children);
    }

    /// <summary>
    /// Builds a "param" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlParam(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("param", children);
    }

    /// <summary>
    /// Builds a virtual "param" node
    /// </summary>
    public static Var<IVNode> HtmlParam(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlParam>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("param", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "param" node
    /// </summary>
    public static Var<IVNode> HtmlParam(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlParam>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("param", buildProps, children);
    }
}
public static partial class HtmlParamExtensions
{
}