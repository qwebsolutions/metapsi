using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML pre tag
/// </summary>
public partial class HtmlPre
{

}
public static partial class HtmlPreControl
{
    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPre(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPre>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPre(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPre(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPre>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlPre(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPre>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlPre>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("pre", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlPre>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("pre", setProps, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlPre>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("pre", setProps, children);
    }

    /// <summary>
    /// Builds a "pre" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("pre", children);
    }

    /// <summary>
    /// Builds a virtual "pre" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlPre>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("pre", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "pre" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlPre(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlPre>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("pre", buildProps, children);
    }
}
public static partial class HtmlPreExtensions
{
}