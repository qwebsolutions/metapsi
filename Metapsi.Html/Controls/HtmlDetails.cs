using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML details tag
/// </summary>
public partial class HtmlDetails
{

}
public static partial class HtmlDetailsControl
{
    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDetails(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDetails>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDetails(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDetails(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDetails>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDetails(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDetails>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDetails>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("details", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDetails>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("details", setProps, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDetails>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("details", setProps, children);
    }

    /// <summary>
    /// Builds a "details" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("details", children);
    }

    /// <summary>
    /// Builds a virtual "details" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDetails>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("details", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "details" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDetails(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDetails>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("details", buildProps, children);
    }
}
public static partial class HtmlDetailsExtensions
{
}