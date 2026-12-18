using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML details tag
/// </summary>
public partial class HtmlDetails
{

}
public static partial class HtmlDetailsControl
{
    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDetails(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDetails>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDetails(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDetails(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDetails>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDetails(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDetails>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDetails>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDetails>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("details", setProps, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDetails>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("details", setProps, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a virtual "details" node
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDetails>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("details", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "details" node
    /// </summary>
    public static Var<IVNode> HtmlDetails(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDetails>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("details", buildProps, children);
    }
}
public static partial class HtmlDetailsExtensions
{
}