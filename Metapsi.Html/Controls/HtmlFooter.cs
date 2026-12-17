using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML footer tag
/// </summary>
public partial class HtmlFooter
{

}
public static partial class HtmlFooterControl
{
    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFooter(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFooter>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFooter(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFooter(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFooter>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFooter(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFooter>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFooter>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("footer", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFooter>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("footer", setProps, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFooter>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("footer", setProps, children);
    }

    /// <summary>
    /// Builds a "footer" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("footer", children);
    }

    /// <summary>
    /// Builds a virtual "footer" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFooter>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("footer", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "footer" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFooter(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFooter>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("footer", buildProps, children);
    }
}
public static partial class HtmlFooterExtensions
{
}