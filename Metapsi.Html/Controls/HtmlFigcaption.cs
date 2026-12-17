using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML figcaption tag
/// </summary>
public partial class HtmlFigcaption
{

}
public static partial class HtmlFigcaptionControl
{
    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigcaption(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigcaption>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigcaption(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigcaption(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigcaption>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigcaption(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigcaption>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigcaption>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figcaption", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFigcaption>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figcaption", setProps, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFigcaption>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figcaption", setProps, children);
    }

    /// <summary>
    /// Builds a "figcaption" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figcaption", children);
    }

    /// <summary>
    /// Builds a virtual "figcaption" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFigcaption>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figcaption", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "figcaption" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigcaption(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFigcaption>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figcaption", buildProps, children);
    }
}
public static partial class HtmlFigcaptionExtensions
{
}