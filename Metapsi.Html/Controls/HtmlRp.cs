using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rp tag
/// </summary>
public partial class HtmlRp
{

}
public static partial class HtmlRpControl
{
    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRp(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRp>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRp(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRp(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlRp>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static IHtmlNode HtmlRp(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRp>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlRp>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRp>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("rp", setProps, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlRp>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rp", setProps, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlRp(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a virtual "rp" node
    /// </summary>
    public static Var<IVNode> HtmlRp(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRp>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("rp", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rp" node
    /// </summary>
    public static Var<IVNode> HtmlRp(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlRp>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("rp", buildProps, children);
    }
}
public static partial class HtmlRpExtensions
{
}