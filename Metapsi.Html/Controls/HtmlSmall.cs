using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML small tag
/// </summary>
public partial class HtmlSmall
{

}
public static partial class HtmlSmallControl
{
    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSmall(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSmall>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSmall(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSmall(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSmall>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSmall(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSmall>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSmall>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("small", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSmall>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("small", setProps, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSmall>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("small", setProps, children);
    }

    /// <summary>
    /// Builds a "small" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("small", children);
    }

    /// <summary>
    /// Builds a virtual "small" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSmall>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("small", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "small" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSmall(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSmall>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("small", buildProps, children);
    }
}
public static partial class HtmlSmallExtensions
{
}