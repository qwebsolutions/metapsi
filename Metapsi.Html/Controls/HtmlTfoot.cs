using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tfoot tag
/// </summary>
public partial class HtmlTfoot
{

}
public static partial class HtmlTfootControl
{
    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTfoot(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTfoot>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTfoot(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTfoot(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTfoot>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTfoot(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTfoot>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTfoot>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTfoot>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("tfoot", setProps, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTfoot>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tfoot", setProps, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a virtual "tfoot" node
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTfoot>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("tfoot", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tfoot" node
    /// </summary>
    public static Var<IVNode> HtmlTfoot(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTfoot>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("tfoot", buildProps, children);
    }
}
public static partial class HtmlTfootExtensions
{
}