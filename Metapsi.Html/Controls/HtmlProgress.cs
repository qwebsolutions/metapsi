using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML progress tag
/// </summary>
public partial class HtmlProgress
{

}
public static partial class HtmlProgressControl
{
    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlProgress(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlProgress>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlProgress(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlProgress(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlProgress>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlProgress(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlProgress>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlProgress>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("progress", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlProgress>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("progress", setProps, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlProgress>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("progress", setProps, children);
    }

    /// <summary>
    /// Builds a "progress" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("progress", children);
    }

    /// <summary>
    /// Builds a virtual "progress" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlProgress>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("progress", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "progress" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlProgress(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlProgress>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("progress", buildProps, children);
    }
}
public static partial class HtmlProgressExtensions
{
}