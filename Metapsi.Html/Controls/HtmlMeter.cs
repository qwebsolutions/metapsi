using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML meter tag
/// </summary>
public partial class HtmlMeter
{

}
public static partial class HtmlMeterControl
{
    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeter(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeter>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeter(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeter(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeter>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlMeter(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeter>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlMeter>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("meter", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMeter>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("meter", setProps, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlMeter>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("meter", setProps, children);
    }

    /// <summary>
    /// Builds a "meter" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("meter", children);
    }

    /// <summary>
    /// Builds a virtual "meter" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMeter>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("meter", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "meter" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlMeter(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlMeter>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("meter", buildProps, children);
    }
}
public static partial class HtmlMeterExtensions
{
}