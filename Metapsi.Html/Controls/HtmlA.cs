using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML a tag
/// </summary>
public partial class HtmlA
{

}
public static partial class HtmlAControl
{
    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlA(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlA>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlA(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlA(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlA>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlA(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlA>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlA>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("a", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlA>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("a", setProps, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlA>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("a", setProps, children);
    }

    /// <summary>
    /// Builds a "a" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("a", children);
    }

    /// <summary>
    /// Builds a virtual "a" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlA>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("a", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "a" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlA(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlA>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("a", buildProps, children);
    }

    /// <summary>
    /// The href attribute of the a tag
    /// </summary>
    public static void SetHref<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> href) where T: HtmlA
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The href attribute of the a tag
    /// </summary>
    public static void SetHref<T>(this Metapsi.IAttributesBuilder<T> b, string href) where T: HtmlA
    {
        b.SetAttribute("href", href);
    }

    /// <summary>
    /// The target attribute of the a tag
    /// </summary>
    public static void SetTarget<T>(this Metapsi.IAttributesBuilder<T> b, Metapsi.Syntax.Var<string> target) where T: HtmlA
    {
        b.SetAttribute("target", target);
    }

    /// <summary>
    /// The target attribute of the a tag
    /// </summary>
    public static void SetTarget<T>(this Metapsi.IAttributesBuilder<T> b, string target) where T: HtmlA
    {
        b.SetAttribute("target", target);
    }
}
public static partial class HtmlAExtensions
{
}