using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ol tag
/// </summary>
public partial class HtmlOl
{

}
public static partial class HtmlOlControl
{
    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOl>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOl(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOl>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOl(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOl>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOl>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ol", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOl>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ol", setProps, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOl>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ol", setProps, children);
    }

    /// <summary>
    /// Builds a "ol" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ol", children);
    }

    /// <summary>
    /// Builds a virtual "ol" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOl>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ol", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ol" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOl>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ol", buildProps, children);
    }
}
public static partial class HtmlOlExtensions
{
}