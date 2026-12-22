using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML meter tag
/// </summary>
public partial class HtmlMeter
{

}
public static partial class HtmlMeterControl
{
    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeter(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMeter>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeter(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeter(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMeter>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMeter(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMeter>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMeter>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMeter>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("meter", setProps, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMeter>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("meter", setProps, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a virtual "meter" node
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMeter>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("meter", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "meter" node
    /// </summary>
    public static Var<IVNode> HtmlMeter(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMeter>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("meter", buildProps, children);
    }
}
public static partial class HtmlMeterExtensions
{
}