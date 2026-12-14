using System;

namespace Metapsi.Html;

/// <summary>
/// A stylesheet, or a grouping at-rule (@media, @supports, @layer x, @container, @scope),
/// which is a stylesheet in a box: rules only, no declarations of its own.
/// </summary>
public class StylesheetBuilder : CssBuilderBase
{
    public StylesheetBuilder(IResourcePathResolver resolver) : this(resolver, new CssRule { Prelude = string.Empty }) { }

    internal StylesheetBuilder(IResourcePathResolver resolver, CssRule rule) : base(resolver, rule) { }

    /// <summary>@import, @charset, @namespace, "@layer a, b" - at-rules without a block.</summary>
    public void AddStatement(string atRule)
    {
        this.Rule.NestedRules.Add(new CssRule { Prelude = ValidAtRule(atRule, nameof(atRule)), IsStatement = true });
    }

    /// <summary>A style rule: selector plus declarations and nested rules.</summary>
    public void AddRule(string selector, Action<CssRuleBuilder> build)
    {
        var rule = new CssRule { Prelude = ValidSelector(selector, nameof(selector)) };
        build(new CssRuleBuilder(this.ResourceResolver, rule));
        this.Rule.NestedRules.Add(rule);
    }

    /// <summary>@media, @supports, @layer name, @container, @scope, @keyframes - at-rules whose block holds rules.</summary>
    public void AddGroup(string atRule, Action<StylesheetBuilder> build)
    {
        var group = new CssRule { Prelude = ValidAtRule(atRule, nameof(atRule)) };
        build(new StylesheetBuilder(this.ResourceResolver, group));
        this.Rule.NestedRules.Add(group);
    }

    /// <summary>@font-face, @page, @property, and keyframe steps (from, to, 50%) - blocks that hold declarations only.</summary>
    public void AddBlock(string prelude, Action<CssDeclarationsBuilder> build)
    {
        var block = new CssRule { Prelude = ValidPrelude(prelude, nameof(prelude)) };
        build(new CssDeclarationsBuilder(this.ResourceResolver, block));
        this.Rule.NestedRules.Add(block);
    }

    public string GetCss(ToCssOptions toCssOptions) => this.Rule.ToCss(toCssOptions);

    public static string GetCss(Action<StylesheetBuilder> build, IResourcePathResolver resourceResolver, ToCssOptions toCssOptions)
    {
        var b = new StylesheetBuilder(resourceResolver);
        build(b);
        return b.GetCss(toCssOptions);
    }
}