using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rb tag
/// </summary>
public partial class HtmlRb
{

}
public static partial class HtmlRbControl
{
    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRb(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRb>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRb(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRb(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRb>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRb(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRb>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRb>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rb", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRb>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rb", setProps, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRb>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rb", setProps, children);
    }

    /// <summary>
    /// Builds a "rb" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rb", children);
    }

    /// <summary>
    /// Builds a virtual "rb" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRb>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rb", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rb" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRb(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRb>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rb", buildProps, children);
    }
}
public static partial class HtmlRbExtensions
{
}