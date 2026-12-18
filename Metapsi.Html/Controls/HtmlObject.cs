using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML object tag
/// </summary>
public partial class HtmlObject
{

}
public static partial class HtmlObjectControl
{
    /// <summary>
    /// Builds a "object" HTML tag
    /// </summary>
    public static IHtmlNode HtmlObject(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlObject>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("object", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "object" HTML tag
    /// </summary>
    public static IHtmlNode HtmlObject(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("object", children);
    }

    /// <summary>
    /// Builds a "object" HTML tag
    /// </summary>
    public static IHtmlNode HtmlObject(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlObject>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("object", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "object" HTML tag
    /// </summary>
    public static IHtmlNode HtmlObject(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("object", children);
    }

    /// <summary>
    /// Builds a "object" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlObject>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("object", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "object" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlObject>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("object", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "object" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlObject>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("object", setProps, children);
    }

    /// <summary>
    /// Builds a "object" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("object", children);
    }

    /// <summary>
    /// Builds a "object" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlObject>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("object", setProps, children);
    }

    /// <summary>
    /// Builds a "object" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlObject(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("object", children);
    }

    /// <summary>
    /// Builds a virtual "object" node
    /// </summary>
    public static Var<IVNode> HtmlObject(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlObject>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("object", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "object" node
    /// </summary>
    public static Var<IVNode> HtmlObject(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlObject>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("object", buildProps, children);
    }
}
public static partial class HtmlObjectExtensions
{
}