using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML ruby tag
/// </summary>
public partial class HtmlRuby
{

}
public static partial class HtmlRubyControl
{
    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRuby(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRuby>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRuby(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRuby(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRuby>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRuby(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRuby>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRuby>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ruby", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRuby>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ruby", setProps, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRuby>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ruby", setProps, children);
    }

    /// <summary>
    /// Builds a "ruby" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ruby", children);
    }

    /// <summary>
    /// Builds a virtual "ruby" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRuby>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("ruby", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "ruby" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRuby(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRuby>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("ruby", buildProps, children);
    }
}
public static partial class HtmlRubyExtensions
{
}