using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dl tag
/// </summary>
public partial class HtmlDl
{

}
public static partial class HtmlDlControl
{
    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDl>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDl(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDl(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlDl>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static IHtmlNode HtmlDl(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDl>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlDl>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDl>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("dl", setProps, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlDl>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dl", setProps, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlDl(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a virtual "dl" node
    /// </summary>
    public static Var<IVNode> HtmlDl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDl>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("dl", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dl" node
    /// </summary>
    public static Var<IVNode> HtmlDl(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlDl>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("dl", buildProps, children);
    }
}
public static partial class HtmlDlExtensions
{
}