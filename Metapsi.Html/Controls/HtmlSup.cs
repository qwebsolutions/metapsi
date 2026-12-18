using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML sup tag
/// </summary>
public partial class HtmlSup
{

}
public static partial class HtmlSupControl
{
    /// <summary>
    /// Builds a "sup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSup>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("sup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSup(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("sup", children);
    }

    /// <summary>
    /// Builds a "sup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSup(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSup>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("sup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sup" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSup(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("sup", children);
    }

    /// <summary>
    /// Builds a "sup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSup>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("sup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sup" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSup>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "sup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSup>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("sup", setProps, children);
    }

    /// <summary>
    /// Builds a "sup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("sup", children);
    }

    /// <summary>
    /// Builds a "sup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSup>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sup", setProps, children);
    }

    /// <summary>
    /// Builds a "sup" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSup(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sup", children);
    }

    /// <summary>
    /// Builds a virtual "sup" node
    /// </summary>
    public static Var<IVNode> HtmlSup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSup>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("sup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "sup" node
    /// </summary>
    public static Var<IVNode> HtmlSup(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSup>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("sup", buildProps, children);
    }
}
public static partial class HtmlSupExtensions
{
}