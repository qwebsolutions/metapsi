using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML input tag
/// </summary>
public partial class HtmlInput
{

}
public static partial class HtmlInputControl
{
    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlInput(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlInput>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlInput(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlInput(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlInput>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlInput(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlInput>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlInput>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("input", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlInput>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("input", setProps, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlInput>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("input", setProps, children);
    }

    /// <summary>
    /// Builds a "input" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("input", children);
    }

    /// <summary>
    /// Builds a virtual "input" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlInput>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("input", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "input" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlInput(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlInput>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("input", buildProps, children);
    }
}
public static partial class HtmlInputExtensions
{
}