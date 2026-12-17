using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML picture tag
/// </summary>
public partial class HtmlPicture
{

}
public static partial class HtmlPictureControl
{
    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPicture(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPicture>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPicture(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPicture(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPicture>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPicture(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPicture>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPicture>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("picture", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlPicture>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("picture", setProps, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlPicture>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("picture", setProps, children);
    }

    /// <summary>
    /// Builds a "picture" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("picture", children);
    }

    /// <summary>
    /// Builds a virtual "picture" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlPicture>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("picture", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "picture" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPicture(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlPicture>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("picture", buildProps, children);
    }
}
public static partial class HtmlPictureExtensions
{
}