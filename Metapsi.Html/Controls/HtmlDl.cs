using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML dl tag
/// </summary>
public partial class HtmlDl
{

}
public static partial class HtmlDlControl
{
    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDl>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDl(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDl(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDl>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlDl(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDl>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlDl>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dl", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDl>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dl", setProps, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlDl>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dl", setProps, children);
    }

    /// <summary>
    /// Builds a "dl" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dl", children);
    }

    /// <summary>
    /// Builds a virtual "dl" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDl>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("dl", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "dl" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlDl(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlDl>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("dl", buildProps, children);
    }
}
public static partial class HtmlDlExtensions
{
}