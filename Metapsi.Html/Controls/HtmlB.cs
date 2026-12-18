using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML b tag
/// </summary>
public partial class HtmlB
{

}
public static partial class HtmlBControl
{
    /// <summary>
    /// Builds a "b" HTML tag
    /// </summary>
    public static IHtmlNode HtmlB(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlB>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("b", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "b" HTML tag
    /// </summary>
    public static IHtmlNode HtmlB(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("b", children);
    }

    /// <summary>
    /// Builds a "b" HTML tag
    /// </summary>
    public static IHtmlNode HtmlB(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlB>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("b", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "b" HTML tag
    /// </summary>
    public static IHtmlNode HtmlB(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("b", children);
    }

    /// <summary>
    /// Builds a "b" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlB>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("b", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "b" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlB>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("b", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "b" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlB>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("b", setProps, children);
    }

    /// <summary>
    /// Builds a "b" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("b", children);
    }

    /// <summary>
    /// Builds a "b" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlB>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("b", setProps, children);
    }

    /// <summary>
    /// Builds a "b" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlB(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("b", children);
    }

    /// <summary>
    /// Builds a virtual "b" node
    /// </summary>
    public static Var<IVNode> HtmlB(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlB>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("b", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "b" node
    /// </summary>
    public static Var<IVNode> HtmlB(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlB>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("b", buildProps, children);
    }
}
public static partial class HtmlBExtensions
{
}