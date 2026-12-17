using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML slot tag
/// </summary>
public partial class HtmlSlot
{

}
public static partial class HtmlSlotControl
{
    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSlot(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSlot>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSlot(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSlot(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSlot>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlSlot(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSlot>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlSlot>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("slot", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSlot>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("slot", setProps, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlSlot>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("slot", setProps, children);
    }

    /// <summary>
    /// Builds a "slot" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("slot", children);
    }

    /// <summary>
    /// Builds a virtual "slot" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSlot>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("slot", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "slot" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlSlot(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlSlot>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("slot", buildProps, children);
    }
}
public static partial class HtmlSlotExtensions
{
}