using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML video tag
/// </summary>
public partial class HtmlVideo
{

}
public static partial class HtmlVideoControl
{
    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlVideo(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlVideo>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlVideo(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlVideo(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlVideo>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlVideo(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlVideo>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlVideo>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("video", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlVideo>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("video", setProps, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlVideo>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("video", setProps, children);
    }

    /// <summary>
    /// Builds a "video" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("video", children);
    }

    /// <summary>
    /// Builds a virtual "video" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlVideo>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("video", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "video" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlVideo(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlVideo>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("video", buildProps, children);
    }
}
public static partial class HtmlVideoExtensions
{
}