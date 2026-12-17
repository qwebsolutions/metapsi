using Metapsi.Hyperapp;
using Metapsi.Syntax;

namespace Metapsi.Html;

public static partial class HtmlAExtensions
{
    public static void SetHref(this IAttributesBuilder<HtmlA> b, Var<string> href)
    {
        b.SetAttribute("href", href);
    }

    public static void SetHref(this IAttributesBuilder<HtmlA> b, string href)
    {
        b.SetHref(b.Const(href));
    }

    public static void SetTarget(this IAttributesBuilder<HtmlA> b, Var<string> target)
    {
        b.SetAttribute("target", target);
    }

    public static void SetTarget(this IAttributesBuilder<HtmlA> b, string target)
    {
        b.SetTarget(b.Const(target));
    }
}
