using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML textarea tag
/// </summary>
public partial class HtmlTextarea
{

}
public static partial class HtmlTextareaControl
{
    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTextarea(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTextarea>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTextarea(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTextarea(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTextarea>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTextarea(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTextarea>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTextarea>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("textarea", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTextarea>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("textarea", setProps, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTextarea>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("textarea", setProps, children);
    }

    /// <summary>
    /// Builds a "textarea" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("textarea", children);
    }

    /// <summary>
    /// Builds a virtual "textarea" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTextarea>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("textarea", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "textarea" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTextarea(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTextarea>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("textarea", buildProps, children);
    }
}
public static partial class HtmlTextareaExtensions
{
}