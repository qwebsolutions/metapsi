using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Metapsi;

public class CssFile : IResourceContent, IProvidesDependencies
{
    public CssFile(string package, string fileName)
    {
        this.Package = package;
        this.FileName = fileName;
        if (!fileName.EndsWith(".css"))
        {
            this.FileName += ".css";
        }
    }

    public string Package { get; }
    public string FileName { get; }

    public List<CssFragment> Fragments { get; set; } = new();

    public IReadOnlyList<IDependency> ProvidedDependencies => Fragments;

    public IReadOnlyList<IDependency> RequiredDependencies => new List<IDependency>();

    public CssFile Add(CssFragment cssFragment)
    {
        if (!Fragments.Any(x => x.DependencyId == cssFragment.DependencyId))
        {
            this.Fragments.Add(cssFragment);
        }
        return this;
    }

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var cssContent = ToCss(resourcePathResolver, options.ToCssOptions);
        var version = hasher.Hash(cssContent);
        return new ResourceContent(
            new ResourceIdentifier(this.Package, version, this.FileName),
            new List<IDependency>(),
            this.Fragments,
            async (stream) =>
            {
                await stream.WriteStringAsync(cssContent);
            });
    }

    public string GetVersion(IResourcePathResolver resourceResolver, IJsonSerializer serializer, IHasher hasher)
    {
        var content = this.ToCss(resourceResolver);
        return hasher.Hash(content);
    }

    public string ToCss(IResourcePathResolver resourceResolver, ToCssOptions toCssOptions = null)
    {
        StylesheetBuilder cssBuilder = new StylesheetBuilder(resourceResolver);
        foreach (var cssFragment in Fragments)
        {
            cssFragment.Builder(cssBuilder);
        }

        return cssBuilder.Rule.ToCss(toCssOptions);
    }

    public async Task WriteAsync(Stream stream, ResourceBuilderOptions options)
    {
        var content = this.ToCss(options.ResourceResolver, options.ToCssOptions);
        await stream.WriteStringAsync(content);
    }
}

public static class CssFileExtensions
{

}
