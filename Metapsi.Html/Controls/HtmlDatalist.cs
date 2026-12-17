using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML datalist tag
/// </summary>
public partial class HtmlDatalist
{

}
public static partial class HtmlDatalistControl
{
    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDatalist(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDatalist>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDatalist(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDatalist(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDatalist>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDatalist(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDatalist>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDatalist>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("datalist", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDatalist>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("datalist", setProps, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDatalist>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("datalist", setProps, children);
    }

    /// <summary>
    /// Builds a "datalist" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("datalist", children);
    }

    /// <summary>
    /// Builds a virtual "datalist" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDatalist>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("datalist", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "datalist" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDatalist(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDatalist>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("datalist", buildProps, children);
    }
}
public static partial class HtmlDatalistExtensions
{
}