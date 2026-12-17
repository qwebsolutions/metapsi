using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rt tag
/// </summary>
public partial class HtmlRt
{

}
public static partial class HtmlRtControl
{
    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRt(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRt>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRt(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRt(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRt>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRt(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRt>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRt>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rt", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRt>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rt", setProps, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRt>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rt", setProps, children);
    }

    /// <summary>
    /// Builds a "rt" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rt", children);
    }

    /// <summary>
    /// Builds a virtual "rt" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRt>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rt", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rt" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRt(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRt>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rt", buildProps, children);
    }
}
public static partial class HtmlRtExtensions
{
}