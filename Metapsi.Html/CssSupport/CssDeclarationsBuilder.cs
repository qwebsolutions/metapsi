using System;

namespace Metapsi.Html;

/// <summary>
/// A block that holds declarations only: @font-face, @page, @property, a keyframe step.
/// </summary>
public class CssDeclarationsBuilder : CssBuilderBase, IStyleBuilder
{
    internal CssDeclarationsBuilder(IResourcePathResolver resolver, CssRule rule) : base(resolver, rule) { }

    public void AddStyle(string property, string value)
    {
        if (!HtmlTag.IsValidCssPropertyName(property))
            throw new ArgumentException($"Invalid CSS property name '{property}'", nameof(property));
        if (value == null)
            throw new ArgumentNullException(nameof(value));
        if (HtmlTag.ContainsStyleEndTag(value))
            throw new ArgumentException($"Invalid CSS value for '{property}'", nameof(value));

        Rule.Declarations[property] = value;
    }
}
