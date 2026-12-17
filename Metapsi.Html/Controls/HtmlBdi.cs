using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML bdi tag
/// </summary>
public partial class HtmlBdi
{

}
public static partial class HtmlBdiControl
{
    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdi(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdi>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdi(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdi(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdi>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdi(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdi>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdi>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdi", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBdi>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdi", setProps, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBdi>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdi", setProps, children);
    }

    /// <summary>
    /// Builds a "bdi" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdi", children);
    }

    /// <summary>
    /// Builds a virtual "bdi" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBdi>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdi", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "bdi" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdi(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBdi>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdi", buildProps, children);
    }
}
public static partial class HtmlBdiExtensions
{
}