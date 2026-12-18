using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ruby tag
/// </summary>
public partial class HtmlRuby
{

}
public static partial class HtmlRubyControl
{
    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRuby(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRuby>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRuby(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRuby(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRuby>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRuby(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRuby>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRuby>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRuby>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("ruby", setProps, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRuby>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ruby", setProps, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a virtual "ruby" node
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRuby>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("ruby", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ruby" node
    /// </summary>
    public static Var<IVNode> HtmlRuby(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRuby>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("ruby", buildProps, children);
    }
}
public static partial class HtmlRubyExtensions
{
}