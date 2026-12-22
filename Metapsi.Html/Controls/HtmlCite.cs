using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML cite tag
/// </summary>
public partial class HtmlCite
{

}
public static partial class HtmlCiteControl
{
    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCite(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCite>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCite(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCite(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlCite>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static IHtmlNode HtmlCite(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCite>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlCite>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCite>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("cite", setProps, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlCite>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("cite", setProps, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlCite(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a virtual "cite" node
    /// </summary>
    public static Var<IVNode> HtmlCite(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCite>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("cite", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "cite" node
    /// </summary>
    public static Var<IVNode> HtmlCite(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlCite>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("cite", buildProps, children);
    }
}
public static partial class HtmlCiteExtensions
{
}