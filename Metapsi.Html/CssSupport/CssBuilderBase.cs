using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

/// <summary>
/// Shared validation and resource access for every CSS builder.
/// </summary>
public abstract class CssBuilderBase : ICanRequestResourcePath
{
    public IResourcePathResolver ResourceResolver { get; }
    internal CssRule Rule { get; }

    internal CssBuilderBase(IResourcePathResolver resolver, CssRule rule)
    {
        this.ResourceResolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        this.Rule = rule;
    }

    public string ResolvePath(ResourceIdentifier resource) => this.ResourceResolver.ResolvePath(resource);

    internal static string ValidPrelude(string prelude, string paramName)
    {
        if (string.IsNullOrWhiteSpace(prelude))
            throw new ArgumentException("A rule needs a selector or an at-rule", paramName);
        if (HtmlTag.ContainsStyleEndTag(prelude))
            throw new ArgumentException($"Invalid CSS rule '{prelude}'", paramName);
        return prelude.Trim();
    }

    internal static string ValidAtRule(string prelude, string paramName)
    {
        prelude = ValidPrelude(prelude, paramName);
        if (prelude[0] != '@')
            throw new ArgumentException($"'{prelude}' is not an at-rule", paramName);
        return prelude;
    }

    internal static string ValidSelector(string selector, string paramName)
    {
        selector = ValidPrelude(selector, paramName);
        if (selector[0] == '@')
            throw new ArgumentException($"'{selector}' is an at-rule; use AddGroup or AddBlock", paramName);
        return selector;
    }
}
