using System;
using System.Collections.Generic;

namespace Metapsi;

public class CssFragment : IDependency
{
    public string DependencyId { get; }
    public Action<StylesheetBuilder> Builder { get; }

    public IReadOnlyList<IDependency> RequiredDependencies => new List<IDependency>();

    public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>() { this };

    public CssFragment(string fragmentId, Action<StylesheetBuilder> builder)
    {
        if (string.IsNullOrEmpty(fragmentId))
            throw new ArgumentNullException(nameof(fragmentId));

        if (builder == null)
            throw new ArgumentNullException(nameof(builder));

        this.DependencyId = fragmentId;
        this.Builder = builder;
    }

    public CssFragment(Func<StylesheetBuilder, string> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));
        this.DependencyId = builder(new StylesheetBuilder(IdentityResolver.Instance));
        this.Builder = (StylesheetBuilder b) => builder(b);
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(this);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(new ResourceIdentifier(resolvingResource.Package, ResourceIdentifier.DynamicVersion, resolvingResource.FileName));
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
            var tag = b.HtmlStyle(b => { }, b => Builder(b));
            return new Metapsi.DependencyImport(tag, this.RequiredDependencies, this.ProvidedDependencies);
        }
    }
}

public static class CssFragmentExtensions
{
    public static string Require(this ICanRequireDependency b, System.Func<StylesheetBuilder, string> build)
    {
        var fragment = new CssFragment(build);
        b.Require(fragment);
        return fragment.DependencyId;
    }

    public static void AddClass(this IAttributesBuilder b, System.Func<StylesheetBuilder, string> build)
    {
        b.AddClass(b.Require(build));
    }
}