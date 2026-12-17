using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML embed tag
/// </summary>
public partial class HtmlEmbed
{

}
public static partial class HtmlEmbedControl
{
    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlEmbed(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlEmbed>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlEmbed(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlEmbed(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlEmbed>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlEmbed(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlEmbed>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlEmbed>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("embed", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlEmbed>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("embed", setProps, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlEmbed>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("embed", setProps, children);
    }

    /// <summary>
    /// Builds a "embed" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("embed", children);
    }

    /// <summary>
    /// Builds a virtual "embed" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlEmbed>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("embed", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "embed" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlEmbed(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlEmbed>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("embed", buildProps, children);
    }
}
public static partial class HtmlEmbedExtensions
{
}