using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

internal class CssRule
{
    /// <summary>Selector or at-rule prelude. Empty only for the stylesheet root.</summary>
    public string Prelude { get; set; }

    /// <summary>At-rule without a block: @import, @charset, @namespace, "@layer a, b".</summary>
    public bool IsStatement { get; set; }

    public List<CssRule> NestedRules { get; set; } = new List<CssRule>();
    public Dictionary<string, string> Declarations { get; set; } = new Dictionary<string, string>();

    public string ToCss(ToCssOptions toCssOptions)
    {
        if (toCssOptions == null) toCssOptions = new ToCssOptions();
        return this.ToCss(toCssOptions, 0);
    }

    private string ToCss(ToCssOptions toCssOptions, int nestingLevel)
    {
        if (string.IsNullOrWhiteSpace(Prelude))
        {
            // stylesheet root: rules only
            return "\n" + string.Join("\n", NestedRules.Select(x => x.ToCss(toCssOptions, nestingLevel)));
        }

        var indent = new string(' ', nestingLevel * toCssOptions.IndentSpaces);

        if (IsStatement)
        {
            return indent + Prelude + ";";
        }

        var declarations = string.Join("\n", Declarations.Select(x => $"  {indent}{x.Key}: {x.Value};"));
        var nested = string.Join("\n", NestedRules.Select(x => x.ToCss(toCssOptions, nestingLevel + 1)));

        var css = indent + Prelude + " {\n";
        if (declarations.Length > 0) css += declarations + "\n";
        if (nested.Length > 0) css += nested + "\n";
        css += indent + "}";
        return css;
    }
}
