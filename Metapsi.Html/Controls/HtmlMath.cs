using Metapsi;
using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML math tag
/// </summary>
public partial class HtmlMath
{

}
public static partial class HtmlMathControl
{
    /// <summary>
    /// Builds a "math" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMath(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMath>> buildAttributes, params IHtmlNode[] children)
    {
        return b.Tag("math", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "math" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMath(this HtmlBuilder b, params IHtmlNode[] children)
    {
        return b.Tag("math", children);
    }

    /// <summary>
    /// Builds a "math" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMath(this HtmlBuilder b, System.Action<AttributesBuilder<HtmlMath>> buildAttributes, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("math", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "math" HTML tag
    /// </summary>
    public static IHtmlNode HtmlMath(this HtmlBuilder b, System.Collections.Generic.List<IHtmlNode> children)
    {
        return b.Tag("math", children);
    }

    /// <summary>
    /// Builds a "math" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMath>> buildAttributes, params Var<IVNode>[] children)
    {
        return b.Tag("math", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "math" HTML tag in a server-side layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ServerLayoutBuilder b, System.Action<AttributesBuilder<HtmlMath>> buildAttributes, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("math", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "math" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMath>> setProps, params Var<IVNode>[] children)
    {
        return b.Tag("math", setProps, children);
    }

    /// <summary>
    /// Builds a "math" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ILayoutBuilder b, params Var<IVNode>[] children)
    {
        return b.Tag("math", children);
    }

    /// <summary>
    /// Builds a "math" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ILayoutBuilder b, System.Action<IAttributesBuilder<HtmlMath>> setProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("math", setProps, children);
    }

    /// <summary>
    /// Builds a "math" node in a shared (server or client) layout
    /// </summary>
    public static Var<IVNode> HtmlMath(this ILayoutBuilder b, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("math", children);
    }

    /// <summary>
    /// Builds a virtual "math" node
    /// </summary>
    public static Var<IVNode> HtmlMath(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMath>> buildProps, params Var<IVNode>[] children)
    {
        return b.Tag("math", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "math" node
    /// </summary>
    public static Var<IVNode> HtmlMath(this ClientLayoutBuilder b, System.Action<HtmlPropsBuilder<HtmlMath>> buildProps, Var<System.Collections.Generic.List<IVNode>> children)
    {
        return b.Tag("math", buildProps, children);
    }
}
public static partial class HtmlMathExtensions
{
}