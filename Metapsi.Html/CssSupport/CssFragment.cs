using System;

namespace Metapsi.Html;


internal sealed class IdentityResolver : IResourceResolver
{
    public static readonly IdentityResolver Instance = new();

    public IResourceRepository Repository => new IdentityRepository();

    public string ResolvePath(ResourceIdentifier r) => $"{r.Package}/{r.FileName}";       // stable, distinct per resource, never served
}

internal sealed class IdentityRepository : IResourceRepository
{
    public static readonly IdentityRepository Instance = new();

    public bool TryGetByDependencyId(string dependencyId, out IResource resource)
    {
        resource = null;
        return false;
    }
}

public class CssFragment : IDependency, IInlineImport
{
    public string DependencyId { get; }
    public Action<StylesheetBuilder> Builder { get; }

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

    public CssFragment(Action<StylesheetBuilder> builder)
    {
        if (builder == null)
            throw new ArgumentNullException(nameof(builder));
        this.Builder = builder;
        //this.DependencyId = WebResourceBuilder.Hash(outRule);
    }

    void IInlineImport.Import(HtmlBuilder b)
    {
        b.HeadAppend(b.HtmlStyle(b => { }, b => Builder(b)));
    }

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        if (!string.IsNullOrEmpty(this.DependencyId))
            return this.DependencyId;

        StylesheetBuilder cssBuilder = new StylesheetBuilder(IdentityResolver.Instance);
        this.Builder(cssBuilder);
        var outRule = cssBuilder.Rule.ToCss(new ToCssOptions());
        return hasher.Hash(outRule);
    }
}

public static class CssFragmentExtensions
{
    public static void Require(this ICanRequireDependency b, System.Action<StylesheetBuilder> build)
    {
        var fragment = new CssFragment(build);
        b.Require(fragment);
    }

    public static string Require(this ICanRequireDependency b, System.Func<StylesheetBuilder, string> build)
    {
        var fragment = new CssFragment(build);
        b.Require(fragment);
        return fragment.DependencyId;
    }

    public static void AddClass(this IHtmlPropsBuilder b, System.Func<StylesheetBuilder, string> build)
    {
        b.AddClass(b.Require(build));
    }
}