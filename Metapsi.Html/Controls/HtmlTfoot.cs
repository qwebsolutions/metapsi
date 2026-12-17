using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML tfoot tag
/// </summary>
public partial class HtmlTfoot
{

}
public static partial class HtmlTfootControl
{
    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTfoot(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTfoot>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTfoot(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTfoot(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTfoot>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlTfoot(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTfoot>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlTfoot>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tfoot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTfoot>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tfoot", setProps, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlTfoot>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tfoot", setProps, children);
    }

    /// <summary>
    /// Builds a "tfoot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tfoot", children);
    }

    /// <summary>
    /// Builds a virtual "tfoot" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTfoot>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("tfoot", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "tfoot" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlTfoot(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlTfoot>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("tfoot", buildProps, children);
    }
}
public static partial class HtmlTfootExtensions
{
}