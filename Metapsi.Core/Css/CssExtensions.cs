using System;

namespace Metapsi;

public static class CssExtensions
{
    public static IHtmlNode HtmlStyle(this HtmlBuilder b, Action<IAttributesBuilder> setAttributes, Action<StylesheetBuilder> addCss)
    {
        var builder = new StylesheetBuilder(b.ResourceResolver);
        addCss(builder);
        return b.Tag(
            "style",
            setAttributes,
            new CssNode
            {
                Rules = builder.Rule.NestedRules
            });
    }

    public static CssFile Add(this CssFile cssFile, string fragmentId, System.Action<StylesheetBuilder> buildFragment)
    {
        cssFile.Add(new CssFragment(fragmentId, buildFragment));
        return cssFile;
    }

    public static CssFile Add(this CssFile cssFile, System.Func<StylesheetBuilder, string> buildFragment)
    {
        cssFile.Add(new CssFragment(buildFragment));
        return cssFile;
    }
}