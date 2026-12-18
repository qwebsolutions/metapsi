using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML main tag
/// </summary>
public partial class HtmlMain
{

}
public static partial class HtmlMainControl
{
    /// <summary>
    /// Builds a "main" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMain(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMain>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("main", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "main" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMain(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("main", children);
    }

    /// <summary>
    /// Builds a "main" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMain(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMain>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("main", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "main" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMain(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("main", children);
    }

    /// <summary>
    /// Builds a "main" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMain>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("main", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "main" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMain>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("main", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "main" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMain>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("main", setProps, children);
    }

    /// <summary>
    /// Builds a "main" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("main", children);
    }

    /// <summary>
    /// Builds a "main" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMain>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("main", setProps, children);
    }

    /// <summary>
    /// Builds a "main" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMain(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("main", children);
    }

    /// <summary>
    /// Builds a virtual "main" node
    /// </summary>
    public static Var<IVNode> HtmlMain(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMain>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("main", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "main" node
    /// </summary>
    public static Var<IVNode> HtmlMain(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMain>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("main", buildProps, children);
    }
}
public static partial class HtmlMainExtensions
{
}