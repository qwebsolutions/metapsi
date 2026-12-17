using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ins tag
/// </summary>
public partial class HtmlIns
{

}
public static partial class HtmlInsControl
{
    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIns(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIns>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIns(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIns(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIns>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlIns(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIns>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlIns>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ins", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlIns>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ins", setProps, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlIns>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ins", setProps, children);
    }

    /// <summary>
    /// Builds a "ins" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ins", children);
    }

    /// <summary>
    /// Builds a virtual "ins" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlIns>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ins", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ins" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlIns(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlIns>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ins", buildProps, children);
    }
}
public static partial class HtmlInsExtensions
{
}