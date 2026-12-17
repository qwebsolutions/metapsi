using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML cite tag
/// </summary>
public partial class HtmlCite
{

}
public static partial class HtmlCiteControl
{
    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCite(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCite>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCite(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCite(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCite>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlCite(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCite>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlCite>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("cite", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCite>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("cite", setProps, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlCite>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("cite", setProps, children);
    }

    /// <summary>
    /// Builds a "cite" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("cite", children);
    }

    /// <summary>
    /// Builds a virtual "cite" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCite>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("cite", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "cite" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlCite(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlCite>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("cite", buildProps, children);
    }
}
public static partial class HtmlCiteExtensions
{
}