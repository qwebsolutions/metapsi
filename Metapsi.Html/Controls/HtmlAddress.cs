using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML address tag
/// </summary>
public partial class HtmlAddress
{

}
public static partial class HtmlAddressControl
{
    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAddress(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAddress>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAddress(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAddress(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlAddress>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static IHtmlNode HtmlAddress(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAddress>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlAddress>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAddress>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("address", setProps, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlAddress>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("address", setProps, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a virtual "address" node
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAddress>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("address", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "address" node
    /// </summary>
    public static Var<IVNode> HtmlAddress(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlAddress>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("address", buildProps, children);
    }
}
public static partial class HtmlAddressExtensions
{
}