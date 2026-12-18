using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML wbr tag
/// </summary>
public partial class HtmlWbr
{

}
public static partial class HtmlWbrControl
{
    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlWbr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlWbr>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlWbr(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlWbr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlWbr>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlWbr(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlWbr>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlWbr>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlWbr>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("wbr", setProps, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlWbr>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("wbr", setProps, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a virtual "wbr" node
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlWbr>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("wbr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "wbr" node
    /// </summary>
    public static Var<IVNode> HtmlWbr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlWbr>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("wbr", buildProps, children);
    }
}
public static partial class HtmlWbrExtensions
{
}