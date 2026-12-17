using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dfn tag
/// </summary>
public partial class HtmlDfn
{

}
public static partial class HtmlDfnControl
{
    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDfn(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDfn>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDfn(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDfn(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDfn>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDfn(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDfn>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDfn>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dfn", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDfn>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dfn", setProps, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDfn>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dfn", setProps, children);
    }

    /// <summary>
    /// Builds a "dfn" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dfn", children);
    }

    /// <summary>
    /// Builds a virtual "dfn" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDfn>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dfn", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dfn" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDfn(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDfn>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dfn", buildProps, children);
    }
}
public static partial class HtmlDfnExtensions
{
}