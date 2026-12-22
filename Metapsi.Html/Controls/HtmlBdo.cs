using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML bdo tag
/// </summary>
public partial class HtmlBdo
{

}
public static partial class HtmlBdoControl
{
    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdo(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBdo>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdo(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdo(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlBdo>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static IHtmlNode HtmlBdo(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBdo>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlBdo>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBdo>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("bdo", setProps, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlBdo>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdo", setProps, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a virtual "bdo" node
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBdo>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("bdo", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "bdo" node
    /// </summary>
    public static Var<IVNode> HtmlBdo(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlBdo>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("bdo", buildProps, children);
    }
}
public static partial class HtmlBdoExtensions
{
}