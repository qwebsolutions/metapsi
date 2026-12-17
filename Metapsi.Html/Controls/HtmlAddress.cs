using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML address tag
/// </summary>
public partial class HtmlAddress
{

}
public static partial class HtmlAddressControl
{
    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAddress(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAddress>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAddress(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAddress(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAddress>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlAddress(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAddress>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlAddress>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("address", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAddress>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("address", setProps, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlAddress>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("address", setProps, children);
    }

    /// <summary>
    /// Builds a "address" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("address", children);
    }

    /// <summary>
    /// Builds a virtual "address" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAddress>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("address", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "address" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlAddress(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlAddress>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("address", buildProps, children);
    }
}
public static partial class HtmlAddressExtensions
{
}