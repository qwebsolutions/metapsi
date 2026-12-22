using System;
using System.Collections.Generic;

namespace Metapsi;

public class CssFragment : IDependency
{
    public string DependencyId { get; }
    public IEnumerable<CssRule> Rules { get; }

    public IReadOnlyList<IDependency> RequiredDependencies { get; }


    public CssFragment(string fragmentId, IEnumerable<CssRule> rules, IReadOnlyList<IDependency> requiredDependencies)
    {
        this.DependencyId = fragmentId;
        this.Rules = rules;
        this.RequiredDependencies = requiredDependencies;
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(b.ResourcePathResolver, this.DependencyId);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(resolvingResource.ResourceIdentifier);
            var tag = b.Tag(
                "link",
                b =>
                {
                    b.SetAttribute("rel", "stylesheet");
                    b.SetAttribute("href", path);
                });
            return new Metapsi.DependencyImport(
                tag,
                resolvingResource.RequiredDependencies,
                resolvingResource.ProvidedDependencies);
        }
        else
        {
            var tag = b.Tag(
                "style",
                new CssNode() { Rules = new List<CssRule>(this.Rules) });

            return new Metapsi.DependencyImport(tag, this.RequiredDependencies, new List<IDependency>() { this });
        }
    }
}

public static class CssFragmentExtensions
{
    public static string Require(this ICanRequireDependency b, System.Func<StylesheetBuilder, string> build)
    {
        var stylesheetBuilder = new StylesheetBuilder(b.ResourcePathResolver);
        var id = build(stylesheetBuilder);
        var rule = stylesheetBuilder.Rule;
        var fragment = new CssFragment(id, new List<CssRule>() { stylesheetBuilder.Rule }, new List<IDependency>());
        b.Require(fragment);
        return fragment.DependencyId;
    }

    public static void Require(this ICanRequireDependency b, System.Action<StylesheetBuilder> build)
    {
        var stylesheetBuilder = new StylesheetBuilder(b.ResourcePathResolver);
        build(stylesheetBuilder);
        var hash = b.Hasher.Hash(stylesheetBuilder.Rule.ToCss(new ToCssOptions()));
        b.Require(new CssFragment(hash, new List<CssRule>() { stylesheetBuilder.Rule }, new List<IDependency>()));
    }

    public static void AddClass(this IAttributesBuilder b, System.Func<StylesheetBuilder, string> build)
    {
        b.AddClass(b.Require(build));
    }
}