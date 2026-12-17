using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML optgroup tag
/// </summary>
public partial class HtmlOptgroup
{

}
public static partial class HtmlOptgroupControl
{
    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOptgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOptgroup>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOptgroup(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOptgroup(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOptgroup>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOptgroup(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOptgroup>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOptgroup>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("optgroup", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOptgroup>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("optgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOptgroup>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("optgroup", setProps, children);
    }

    /// <summary>
    /// Builds a "optgroup" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("optgroup", children);
    }

    /// <summary>
    /// Builds a virtual "optgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOptgroup>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("optgroup", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "optgroup" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOptgroup(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOptgroup>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("optgroup", buildProps, children);
    }
}
public static partial class HtmlOptgroupExtensions
{
}