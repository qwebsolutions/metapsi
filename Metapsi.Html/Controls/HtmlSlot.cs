using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML slot tag
/// </summary>
public partial class HtmlSlot
{

}
public static partial class HtmlSlotControl
{
    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSlot(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSlot>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSlot(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSlot(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlSlot>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static IHtmlNode HtmlSlot(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSlot>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlSlot>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSlot>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("slot", setProps, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlSlot>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("slot", setProps, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a virtual "slot" node
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSlot>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("slot", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "slot" node
    /// </summary>
    public static Var<IVNode> HtmlSlot(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlSlot>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("slot", buildProps, children);
    }
}
public static partial class HtmlSlotExtensions
{
}