using System;
using System.Collections.Generic;

namespace Metapsi.Html;

//internal sealed class IdentityRepository : IResourceRepository
//{
//    public static readonly IdentityRepository Instance = new();

//    public bool TryGetByDependencyId(string dependencyId, out IResourceContent resource)
//    {
//        resource = null;
//        return false;
//    }
//}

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

    //public CssFragment(Action<StylesheetBuilder> builder)
    //{
    //    if (builder == null)
    //        throw new ArgumentNullException(nameof(builder));
    //    this.Builder = builder;
    //    //this.DependencyId = WebResourceBuilder.Hash(outRule);
    //}

    //void IInlineImport.Import(HtmlBuilder b)
    //{
    //    b.HeadAppend(b.HtmlStyle(b => { }, b => Builder(b)));
    //}

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        if (!string.IsNullOrEmpty(this.DependencyId))
            return this.DependencyId;

        StylesheetBuilder cssBuilder = new StylesheetBuilder(IdentityResolver.Instance);
        this.Builder(cssBuilder);
        var outRule = cssBuilder.Rule.ToCss(new ToCssOptions());
        return hasher.Hash(outRule);
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(this);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(new ResourceIdentifier(resolvingResource.Package, ResourceIdentifier.DynamicVersion, resolvingResource.FileName));
            var tag = b.HtmlLink(
                    b =>
                    {
                        b.SetRel("stylesheet");
                        b.SetHref(path);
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