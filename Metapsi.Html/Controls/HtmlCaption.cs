using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML caption tag
/// </summary>
public partial class HtmlCaption
{

}
public static partial class HtmlCaptionControl
{
    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCaption(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCaption>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCaption(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCaption(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCaption>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCaption(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCaption>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCaption>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("caption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCaption>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("caption", setProps, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCaption>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("caption", setProps, children);
    }

    /// <summary>
    /// Builds a "caption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("caption", children);
    }

    /// <summary>
    /// Builds a virtual "caption" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCaption>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("caption", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "caption" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCaption(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCaption>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("caption", buildProps, children);
    }
}
public static partial class HtmlCaptionExtensions
{
}