using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML u tag
/// </summary>
public partial class HtmlU
{

}
public static partial class HtmlUControl
{
    /// <summary>
    /// Builds a "u" HTML tag
    /// </summary>
    public static IHtmlNode HtmlU(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlU>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("u", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "u" HTML tag
    /// </summary>
    public static IHtmlNode HtmlU(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("u", children);
    }

    /// <summary>
    /// Builds a "u" HTML tag
    /// </summary>
    public static IHtmlNode HtmlU(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlU>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("u", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "u" HTML tag
    /// </summary>
    public static IHtmlNode HtmlU(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("u", children);
    }

    /// <summary>
    /// Builds a "u" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlU>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("u", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "u" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlU>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("u", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "u" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlU>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("u", setProps, children);
    }

    /// <summary>
    /// Builds a "u" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("u", children);
    }

    /// <summary>
    /// Builds a "u" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlU>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("u", setProps, children);
    }

    /// <summary>
    /// Builds a "u" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlU(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("u", children);
    }

    /// <summary>
    /// Builds a virtual "u" node
    /// </summary>
    public static Var<IVNode> HtmlU(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlU>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("u", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "u" node
    /// </summary>
    public static Var<IVNode> HtmlU(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlU>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("u", buildProps, children);
    }
}
public static partial class HtmlUExtensions
{
}