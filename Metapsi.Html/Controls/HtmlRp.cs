using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML rp tag
/// </summary>
public partial class HtmlRp
{

}
public static partial class HtmlRpControl
{
    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRp(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRp>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRp(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRp(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRp>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlRp(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRp>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlRp>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rp", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRp>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rp", setProps, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlRp>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rp", setProps, children);
    }

    /// <summary>
    /// Builds a "rp" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rp", children);
    }

    /// <summary>
    /// Builds a virtual "rp" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRp>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("rp", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "rp" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlRp(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlRp>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("rp", buildProps, children);
    }
}
public static partial class HtmlRpExtensions
{
}