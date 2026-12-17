using Metapsi.Syntax;
using Metapsi.Html;
using Metapsi.Hyperapp;

namespace Metapsi.Html;

/// <summary>
/// The HTML bdo tag
/// </summary>
public partial class HtmlBdo
{

}
public static partial class HtmlBdoControl
{
    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdo(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdo>> buildAttributes, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdo(this Metapsi.Html.HtmlBuilder b, params Metapsi.Html.IHtmlNode[] children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdo(this Metapsi.Html.HtmlBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdo>> buildAttributes, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag
    /// </summary>
    public static Metapsi.Html.IHtmlNode HtmlBdo(this Metapsi.Html.HtmlBuilder b, System.Collections.Generic.List<Metapsi.Html.IHtmlNode> children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdo>> buildAttributes, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" HTML tag in a server-side layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ServerLayoutBuilder b, System.Action<Metapsi.Html.AttributesBuilder<HtmlBdo>> buildAttributes, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdo", buildAttributes, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBdo>> setProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdo", setProps, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ILayoutBuilder b, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ILayoutBuilder b, System.Action<Metapsi.IAttributesBuilder<HtmlBdo>> setProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdo", setProps, children);
    }

    /// <summary>
    /// Builds a "bdo" node in a shared (server or client) layout
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ILayoutBuilder b, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdo", children);
    }

    /// <summary>
    /// Builds a virtual "bdo" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBdo>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag("bdo", buildProps, children);
    }

    /// <summary>
    /// Builds a virtual "bdo" node
    /// </summary>
    public static Metapsi.Syntax.Var<Metapsi.Html.IVNode> HtmlBdo(this Metapsi.Html.ClientLayoutBuilder b, System.Action<Metapsi.Syntax.HtmlPropsBuilder<HtmlBdo>> buildProps, Metapsi.Syntax.Var<System.Collections.Generic.List<Metapsi.Html.IVNode>> children)
    {
        return b.Tag("bdo", buildProps, children);
    }
}
public static partial class HtmlBdoExtensions
{
}