using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML kbd tag
/// </summary>
public partial class HtmlKbd
{

}
public static partial class HtmlKbdControl
{
    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlKbd(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlKbd>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlKbd(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlKbd(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlKbd>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlKbd(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlKbd>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlKbd>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("kbd", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlKbd>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("kbd", setProps, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlKbd>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("kbd", setProps, children);
    }

    /// <summary>
    /// Builds a "kbd" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("kbd", children);
    }

    /// <summary>
    /// Builds a virtual "kbd" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlKbd>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("kbd", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "kbd" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlKbd(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlKbd>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("kbd", buildProps, children);
    }
}
public static partial class HtmlKbdExtensions
{
}