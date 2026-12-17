using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML template tag
/// </summary>
public partial class HtmlTemplate
{

}
public static partial class HtmlTemplateControl
{
    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTemplate(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTemplate>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTemplate(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTemplate(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTemplate>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTemplate(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTemplate>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTemplate>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("template", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTemplate>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("template", setProps, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTemplate>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("template", setProps, children);
    }

    /// <summary>
    /// Builds a "template" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("template", children);
    }

    /// <summary>
    /// Builds a virtual "template" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTemplate>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("template", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "template" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTemplate(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTemplate>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("template", buildProps, children);
    }
}
public static partial class HtmlTemplateExtensions
{
}