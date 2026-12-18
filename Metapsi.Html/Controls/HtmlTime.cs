using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML time tag
/// </summary>
public partial class HtmlTime
{

}
public static partial class HtmlTimeControl
{
    /// <summary>
    /// Builds a "time" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTime(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTime>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("time", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "time" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTime(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("time", children);
    }

    /// <summary>
    /// Builds a "time" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTime(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTime>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("time", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "time" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTime(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("time", children);
    }

    /// <summary>
    /// Builds a "time" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTime>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("time", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "time" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTime>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("time", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "time" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTime>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("time", setProps, children);
    }

    /// <summary>
    /// Builds a "time" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("time", children);
    }

    /// <summary>
    /// Builds a "time" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTime>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("time", setProps, children);
    }

    /// <summary>
    /// Builds a "time" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTime(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("time", children);
    }

    /// <summary>
    /// Builds a virtual "time" node
    /// </summary>
    public static Var<IVNode> HtmlTime(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTime>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("time", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "time" node
    /// </summary>
    public static Var<IVNode> HtmlTime(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTime>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("time", buildProps, children);
    }
}
public static partial class HtmlTimeExtensions
{
}