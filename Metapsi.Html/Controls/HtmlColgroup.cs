using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML colgroup tag
/// </summary>
public partial class HtmlColgroup
{

}
public static partial class HtmlColgroupControl
{
    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlColgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlColgroup>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlColgroup(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlColgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlColgroup>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlColgroup(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlColgroup>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlColgroup>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("colgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlColgroup>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("colgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlColgroup>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("colgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "colgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("colgroup", children);
    }

    /// <summary>
    /// Builds a virtual "colgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlColgroup>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("colgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "colgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlColgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlColgroup>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("colgroup", buildProps, children);
    }
}
public static partial class HtmlColgroupExtensions
{
}