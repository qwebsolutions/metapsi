using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML output tag
/// </summary>
public partial class HtmlOutput
{

}
public static partial class HtmlOutputControl
{
    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOutput(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOutput>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOutput(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOutput(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOutput>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlOutput(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOutput>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlOutput>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("output", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOutput>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("output", setProps, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlOutput>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("output", setProps, children);
    }

    /// <summary>
    /// Builds a "output" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("output", children);
    }

    /// <summary>
    /// Builds a virtual "output" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOutput>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("output", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "output" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlOutput(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlOutput>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("output", buildProps, children);
    }
}
public static partial class HtmlOutputExtensions
{
}