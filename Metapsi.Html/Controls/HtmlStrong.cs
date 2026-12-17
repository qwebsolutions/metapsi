using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML strong tag
/// </summary>
public partial class HtmlStrong
{

}
public static partial class HtmlStrongControl
{
    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStrong(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStrong>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStrong(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStrong(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStrong>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlStrong(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStrong>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlStrong>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("strong", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlStrong>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("strong", setProps, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlStrong>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("strong", setProps, children);
    }

    /// <summary>
    /// Builds a "strong" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("strong", children);
    }

    /// <summary>
    /// Builds a virtual "strong" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlStrong>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("strong", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "strong" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlStrong(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlStrong>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("strong", buildProps, children);
    }
}
public static partial class HtmlStrongExtensions
{
}