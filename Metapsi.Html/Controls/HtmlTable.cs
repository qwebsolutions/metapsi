using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML table tag
/// </summary>
public partial class HtmlTable
{

}
public static partial class HtmlTableControl
{
    /// <summary>
    /// Builds a "table" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTable(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTable>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("table", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "table" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTable(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("table", children);
    }

    /// <summary>
    /// Builds a "table" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTable(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlTable>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("table", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "table" HTML tag
    /// </summary>
    public static IHtmlNode HtmlTable(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("table", children);
    }

    /// <summary>
    /// Builds a "table" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTable>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("table", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "table" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlTable>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("table", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "table" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTable>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("table", setProps, children);
    }

    /// <summary>
    /// Builds a "table" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("table", children);
    }

    /// <summary>
    /// Builds a "table" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlTable>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("table", setProps, children);
    }

    /// <summary>
    /// Builds a "table" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlTable(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("table", children);
    }

    /// <summary>
    /// Builds a virtual "table" node
    /// </summary>
    public static Var<IVNode> HtmlTable(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTable>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("table", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "table" node
    /// </summary>
    public static Var<IVNode> HtmlTable(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlTable>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("table", buildProps, children);
    }
}
public static partial class HtmlTableExtensions
{
}