using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML mark tag
/// </summary>
public partial class HtmlMark
{

}
public static partial class HtmlMarkControl
{
    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMark(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMark>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMark(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMark(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMark>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMark(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMark>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMark>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("mark", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMark>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("mark", setProps, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMark>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("mark", setProps, children);
    }

    /// <summary>
    /// Builds a "mark" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("mark", children);
    }

    /// <summary>
    /// Builds a virtual "mark" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMark>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("mark", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "mark" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMark(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMark>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("mark", buildProps, children);
    }
}
public static partial class HtmlMarkExtensions
{
}