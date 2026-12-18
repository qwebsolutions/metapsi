using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ins tag
/// </summary>
public partial class HtmlIns
{

}
public static partial class HtmlInsControl
{
    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIns(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlIns>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIns(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIns(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlIns>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static IHtmlNode HtmlIns(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlIns>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlIns>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlIns>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("ins", setProps, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlIns>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ins", setProps, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlIns(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a virtual "ins" node
    /// </summary>
    public static Var<IVNode> HtmlIns(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlIns>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("ins", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ins" node
    /// </summary>
    public static Var<IVNode> HtmlIns(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlIns>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ins", buildProps, children);
    }
}
public static partial class HtmlInsExtensions
{
}