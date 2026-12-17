using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML figure tag
/// </summary>
public partial class HtmlFigure
{

}
public static partial class HtmlFigureControl
{
    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigure(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigure>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigure(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigure(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigure>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFigure(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigure>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFigure>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figure", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFigure>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figure", setProps, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFigure>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figure", setProps, children);
    }

    /// <summary>
    /// Builds a "figure" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figure", children);
    }

    /// <summary>
    /// Builds a virtual "figure" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFigure>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("figure", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "figure" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFigure(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFigure>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("figure", buildProps, children);
    }
}
public static partial class HtmlFigureExtensions
{
}