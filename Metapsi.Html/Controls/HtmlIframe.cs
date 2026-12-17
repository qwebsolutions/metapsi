using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML iframe tag
/// </summary>
public partial class HtmlIframe
{

}
public static partial class HtmlIframeControl
{
    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIframe(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIframe>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIframe(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIframe(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIframe>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIframe(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIframe>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIframe>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("iframe", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlIframe>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("iframe", setProps, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlIframe>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("iframe", setProps, children);
    }

    /// <summary>
    /// Builds a "iframe" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("iframe", children);
    }

    /// <summary>
    /// Builds a virtual "iframe" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlIframe>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("iframe", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "iframe" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIframe(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlIframe>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("iframe", buildProps, children);
    }
}
public static partial class HtmlIframeExtensions
{
}