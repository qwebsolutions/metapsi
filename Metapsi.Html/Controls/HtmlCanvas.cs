using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML canvas tag
/// </summary>
public partial class HtmlCanvas
{

}
public static partial class HtmlCanvasControl
{
    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCanvas(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCanvas>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCanvas(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCanvas(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCanvas>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCanvas(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCanvas>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCanvas>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("canvas", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCanvas>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("canvas", setProps, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCanvas>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("canvas", setProps, children);
    }

    /// <summary>
    /// Builds a "canvas" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("canvas", children);
    }

    /// <summary>
    /// Builds a virtual "canvas" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCanvas>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("canvas", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "canvas" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCanvas(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCanvas>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("canvas", buildProps, children);
    }
}
public static partial class HtmlCanvasExtensions
{
}