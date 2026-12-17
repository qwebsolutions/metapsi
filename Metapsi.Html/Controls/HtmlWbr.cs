using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML wbr tag
/// </summary>
public partial class HtmlWbr
{

}
public static partial class HtmlWbrControl
{
    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlWbr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlWbr>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlWbr(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlWbr(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlWbr>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlWbr(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlWbr>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlWbr>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("wbr", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlWbr>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("wbr", setProps, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlWbr>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("wbr", setProps, children);
    }

    /// <summary>
    /// Builds a "wbr" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("wbr", children);
    }

    /// <summary>
    /// Builds a virtual "wbr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlWbr>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("wbr", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "wbr" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlWbr(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlWbr>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("wbr", buildProps, children);
    }
}
public static partial class HtmlWbrExtensions
{
}