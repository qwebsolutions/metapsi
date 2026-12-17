using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML h5 tag
/// </summary>
public partial class HtmlH5
{

}
public static partial class HtmlH5Control
{
    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH5(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH5>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH5(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH5(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH5>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlH5(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH5>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlH5>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h5", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH5>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h5", setProps, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlH5>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h5", setProps, children);
    }

    /// <summary>
    /// Builds a "h5" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h5", children);
    }

    /// <summary>
    /// Builds a virtual "h5" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH5>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("h5", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "h5" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlH5(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlH5>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("h5", buildProps, children);
    }
}
public static partial class HtmlH5Extensions
{
}