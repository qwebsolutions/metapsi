using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML hgroup tag
/// </summary>
public partial class HtmlHgroup
{

}
public static partial class HtmlHgroupControl
{
    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHgroup>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHgroup(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHgroup>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHgroup(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHgroup>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHgroup>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHgroup>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHgroup>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "hgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hgroup", children);
    }

    /// <summary>
    /// Builds a virtual "hgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHgroup>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "hgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHgroup>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hgroup", buildProps, children);
    }
}
public static partial class HtmlHgroupExtensions
{
}