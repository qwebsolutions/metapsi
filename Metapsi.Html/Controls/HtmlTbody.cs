using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tbody tag
/// </summary>
public partial class HtmlTbody
{

}
public static partial class HtmlTbodyControl
{
    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTbody(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTbody>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTbody(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTbody(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTbody>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTbody(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTbody>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTbody>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tbody", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTbody>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tbody", setProps, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTbody>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tbody", setProps, children);
    }

    /// <summary>
    /// Builds a "tbody" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tbody", children);
    }

    /// <summary>
    /// Builds a virtual "tbody" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTbody>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tbody", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tbody" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTbody(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTbody>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tbody", buildProps, children);
    }
}
public static partial class HtmlTbodyExtensions
{
}