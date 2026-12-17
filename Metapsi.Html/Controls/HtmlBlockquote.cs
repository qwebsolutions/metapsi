using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML blockquote tag
/// </summary>
public partial class HtmlBlockquote
{

}
public static partial class HtmlBlockquoteControl
{
    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBlockquote(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBlockquote>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBlockquote(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBlockquote(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBlockquote>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBlockquote(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBlockquote>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBlockquote>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("blockquote", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBlockquote>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("blockquote", setProps, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBlockquote>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("blockquote", setProps, children);
    }

    /// <summary>
    /// Builds a "blockquote" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("blockquote", children);
    }

    /// <summary>
    /// Builds a virtual "blockquote" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBlockquote>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("blockquote", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "blockquote" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBlockquote(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBlockquote>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("blockquote", buildProps, children);
    }
}
public static partial class HtmlBlockquoteExtensions
{
}