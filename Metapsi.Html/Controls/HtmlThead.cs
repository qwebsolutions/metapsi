using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML thead tag
/// </summary>
public partial class HtmlThead
{

}
public static partial class HtmlTheadControl
{
    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlThead(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlThead>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlThead(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlThead(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlThead>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlThead(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlThead>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlThead>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("thead", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlThead>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("thead", setProps, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlThead>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("thead", setProps, children);
    }

    /// <summary>
    /// Builds a "thead" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("thead", children);
    }

    /// <summary>
    /// Builds a virtual "thead" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlThead>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("thead", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "thead" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlThead(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlThead>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("thead", buildProps, children);
    }
}
public static partial class HtmlTheadExtensions
{
}