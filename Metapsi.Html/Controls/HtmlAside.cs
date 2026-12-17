using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML aside tag
/// </summary>
public partial class HtmlAside
{

}
public static partial class HtmlAsideControl
{
    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAside(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAside>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAside(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAside(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAside>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAside(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAside>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAside>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("aside", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAside>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("aside", setProps, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAside>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("aside", setProps, children);
    }

    /// <summary>
    /// Builds a "aside" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("aside", children);
    }

    /// <summary>
    /// Builds a virtual "aside" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAside>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("aside", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "aside" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAside(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAside>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("aside", buildProps, children);
    }
}
public static partial class HtmlAsideExtensions
{
}