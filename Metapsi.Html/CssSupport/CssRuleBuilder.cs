using System;

namespace Metapsi.Html;

/// <summary>
/// A style rule: declarations plus nested rules. Anything nested under a style rule
/// (a nested selector, @media, @supports, @container...) is itself a style rule,
/// because declarations inside it apply to the enclosing selector.
/// </summary>
public class CssRuleBuilder : CssDeclarationsBuilder
{
    internal CssRuleBuilder(IResourcePathResolver resolver, CssRule rule) : base(resolver, rule) { }

    public void AddRule(string prelude, Action<CssRuleBuilder> build)
    {
        var nested = new CssRule { Prelude = ValidPrelude(prelude, nameof(prelude)) };
        build(new CssRuleBuilder(this.ResourceResolver, nested));
        this.Rule.NestedRules.Add(nested);
    }
}
