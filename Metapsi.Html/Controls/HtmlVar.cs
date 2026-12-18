using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML var tag
/// </summary>
public partial class HtmlVar
{

}
public static partial class HtmlVarControl
{
    /// <summary>
    /// Builds a "var" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVar(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlVar>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("var", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "var" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVar(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("var", children);
    }

    /// <summary>
    /// Builds a "var" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVar(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlVar>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("var", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "var" HTML tag
    /// </summary>
    public static IHtmlNode HtmlVar(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("var", children);
    }

    /// <summary>
    /// Builds a "var" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlVar>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("var", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "var" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlVar>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("var", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "var" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlVar>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("var", setProps, children);
    }

    /// <summary>
    /// Builds a "var" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("var", children);
    }

    /// <summary>
    /// Builds a "var" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlVar>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("var", setProps, children);
    }

    /// <summary>
    /// Builds a "var" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlVar(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("var", children);
    }

    /// <summary>
    /// Builds a virtual "var" node
    /// </summary>
    public static Var<IVNode> HtmlVar(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlVar>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("var", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "var" node
    /// </summary>
    public static Var<IVNode> HtmlVar(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlVar>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("var", buildProps, children);
    }
}
public static partial class HtmlVarExtensions
{
}