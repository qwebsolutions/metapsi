using System;

namespace Metapsi;

public static class CssExtensions
{
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, Action<IAttributesBuilder> setAttributes, Action<StylesheetBuilder> addCss)
    {
        var builder = new StylesheetBuilder(b.ResourcePathResolver);
        addCss(builder);
        return b.Tag(
            "style",
            setAttributes,
            new CssNode
            {
                Rules = builder.Rule.NestedRules
            });
    }
}