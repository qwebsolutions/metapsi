using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML hr tag
/// </summary>
public partial class HtmlHr
{

}
public static partial class HtmlHrControl
{
    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHr>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHr(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHr>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlHr(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHr>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlHr>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHr>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hr", setProps, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlHr>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hr", setProps, children);
    }

    /// <summary>
    /// Builds a "hr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hr", children);
    }

    /// <summary>
    /// Builds a virtual "hr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHr>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("hr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "hr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlHr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlHr>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("hr", buildProps, children);
    }
}
public static partial class HtmlHrExtensions
{
}