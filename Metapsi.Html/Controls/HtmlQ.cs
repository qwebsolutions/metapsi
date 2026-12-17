using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML q tag
/// </summary>
public partial class HtmlQ
{

}
public static partial class HtmlQControl
{
    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlQ(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlQ>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlQ(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlQ(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlQ>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlQ(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlQ>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlQ>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("q", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlQ>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("q", setProps, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlQ>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("q", setProps, children);
    }

    /// <summary>
    /// Builds a "q" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("q", children);
    }

    /// <summary>
    /// Builds a virtual "q" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlQ>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("q", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "q" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlQ(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlQ>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("q", buildProps, children);
    }
}
public static partial class HtmlQExtensions
{
}