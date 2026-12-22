using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML data tag
/// </summary>
public partial class HtmlData
{

}
public static partial class HtmlDataControl
{
    /// <summary>
    /// Builds a "data" HTML tag
    /// </summary>
    public static IHtmlNode HtmlData(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlData>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("data", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "data" HTML tag
    /// </summary>
    public static IHtmlNode HtmlData(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("data", children);
    }

    /// <summary>
    /// Builds a "data" HTML tag
    /// </summary>
    public static IHtmlNode HtmlData(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlData>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("data", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "data" HTML tag
    /// </summary>
    public static IHtmlNode HtmlData(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("data", children);
    }

    /// <summary>
    /// Builds a "data" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlData>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("data", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "data" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlData>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("data", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "data" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlData>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("data", setProps, children);
    }

    /// <summary>
    /// Builds a "data" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("data", children);
    }

    /// <summary>
    /// Builds a "data" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlData>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("data", setProps, children);
    }

    /// <summary>
    /// Builds a "data" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlData(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("data", children);
    }

    /// <summary>
    /// Builds a virtual "data" node
    /// </summary>
    public static Var<IVNode> HtmlData(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlData>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("data", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "data" node
    /// </summary>
    public static Var<IVNode> HtmlData(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlData>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("data", buildProps, children);
    }
}
public static partial class HtmlDataExtensions
{
}