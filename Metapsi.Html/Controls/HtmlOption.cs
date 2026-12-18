using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML option tag
/// </summary>
public partial class HtmlOption
{

}
public static partial class HtmlOptionControl
{
    /// <summary>
    /// Builds a "option" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOption>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("option", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "option" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOption(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("option", children);
    }

    /// <summary>
    /// Builds a "option" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOption(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlOption>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("option", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "option" HTML tag
    /// </summary>
    public static IHtmlNode HtmlOption(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("option", children);
    }

    /// <summary>
    /// Builds a "option" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOption>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("option", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "option" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlOption>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("option", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "option" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOption>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("option", setProps, children);
    }

    /// <summary>
    /// Builds a "option" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("option", children);
    }

    /// <summary>
    /// Builds a "option" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlOption>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("option", setProps, children);
    }

    /// <summary>
    /// Builds a "option" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlOption(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("option", children);
    }

    /// <summary>
    /// Builds a virtual "option" node
    /// </summary>
    public static Var<IVNode> HtmlOption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOption>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("option", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "option" node
    /// </summary>
    public static Var<IVNode> HtmlOption(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlOption>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("option", buildProps, children);
    }
}
public static partial class HtmlOptionExtensions
{
}