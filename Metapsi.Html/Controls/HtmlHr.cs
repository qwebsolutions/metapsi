using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML hr tag
/// </summary>
public partial class HtmlHr
{

}
public static partial class HtmlHrControl
{
    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHr>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHr(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHr(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlHr>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static IHtmlNode HtmlHr(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHr>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlHr>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHr>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("hr", setProps, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlHr>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hr", setProps, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlHr(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a virtual "hr" node
    /// </summary>
    public static Var<IVNode> HtmlHr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHr>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("hr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "hr" node
    /// </summary>
    public static Var<IVNode> HtmlHr(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlHr>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("hr", buildProps, children);
    }
}
public static partial class HtmlHrExtensions
{
}