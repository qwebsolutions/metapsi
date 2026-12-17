using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML fieldset tag
/// </summary>
public partial class HtmlFieldset
{

}
public static partial class HtmlFieldsetControl
{
    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFieldset(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFieldset>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFieldset(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFieldset(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFieldset>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlFieldset(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFieldset>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlFieldset>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("fieldset", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFieldset>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("fieldset", setProps, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlFieldset>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("fieldset", setProps, children);
    }

    /// <summary>
    /// Builds a "fieldset" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("fieldset", children);
    }

    /// <summary>
    /// Builds a virtual "fieldset" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFieldset>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("fieldset", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "fieldset" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlFieldset(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlFieldset>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("fieldset", buildProps, children);
    }
}
public static partial class HtmlFieldsetExtensions
{
}