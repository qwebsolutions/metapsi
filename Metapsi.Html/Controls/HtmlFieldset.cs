using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML fieldset tag
/// </summary>
public partial class HtmlFieldset
{

}
public static partial class HtmlFieldsetControl
{
    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFieldset(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFieldset>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFieldset(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFieldset(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlFieldset>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static IHtmlNode HtmlFieldset(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFieldset>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlFieldset>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFieldset>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("fieldset", setProps, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlFieldset>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("fieldset", setProps, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a virtual "fieldset" node
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFieldset>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("fieldset", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "fieldset" node
    /// </summary>
    public static Var<IVNode> HtmlFieldset(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlFieldset>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("fieldset", buildProps, children);
    }
}
public static partial class HtmlFieldsetExtensions
{
}