using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML a tag
/// </summary>
public partial class HtmlA
{

}
public static partial class HtmlAControl
{
    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static IHtmlNode HtmlA(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlA>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static IHtmlNode HtmlA(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static IHtmlNode HtmlA(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlA>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static IHtmlNode HtmlA(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlA>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlA>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlA>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("a", setProps, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlA>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("a", setProps, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlA(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a virtual "a" node
    /// </summary>
    public static Var<IVNode> HtmlA(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlA>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("a", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "a" node
    /// </summary>
    public static Var<IVNode> HtmlA(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlA>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("a", buildProps, children);
    }

    /// <summary>
    /// The href attribute of the a tag
    /// </summary>
    public static void SetHref<T>(this IAttributesBuilder<T> b, Var<string> href) where T: HtmlA
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The href attribute of the a tag
    /// </summary>
    public static void SetHref<T>(this IAttributesBuilder<T> b, string href) where T: HtmlA
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The target attribute of the a tag
    /// </summary>
    public static void SetTarget<T>(this IAttributesBuilder<T> b, Var<string> target) where T: HtmlA
    {
        b.SetAttribute("target", target);
    }

    /// <summary>
    /// The target attribute of the a tag
    /// </summary>
    public static void SetTarget<T>(this IAttributesBuilder<T> b, string target) where T: HtmlA
    {
        b.SetAttribute("target", target);
    }
}
public static partial class HtmlAExtensions
{
}