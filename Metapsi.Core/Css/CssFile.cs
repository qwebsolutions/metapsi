using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metapsi;

public class CssFile : IResourceContent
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

    public List<Func<IResourcePathResolver, CssFragment>> BuildFragments { get; set; } = new();

    public CssFile Add(Func<IResourcePathResolver, CssFragment> buildFragment)
    {
        this.BuildFragments.Add(buildFragment);
        return this;
    }

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        StringBuilder contentBuilder = new StringBuilder();
        var requiredDependencies = new List<IDependency>();
        var providedDependencies = new List<IDependency>();

        //StylesheetBuilder cssBuilder = new StylesheetBuilder(resourcePathResolver);
        foreach (var buildFragment in this.BuildFragments)
        {
            var fragment = buildFragment(resourcePathResolver);
            requiredDependencies.AddRange(fragment.RequiredDependencies);
            foreach (var rule in fragment.Rules)
            {
                contentBuilder.AppendLine(rule.ToCss(options.ToCssOptions));
            }
            providedDependencies.Add(fragment);
        }

        //var cssContent = ToCss(resourcePathResolver, options.ToCssOptions);
        var cssContent = contentBuilder.ToString();
        var version = hasher.Hash(cssContent);
        return new ResourceContent(
            new ResourceIdentifier(this.Package, version, this.FileName),
            requiredDependencies,
            providedDependencies,
            async (stream) =>
            {
                await stream.WriteStringAsync(cssContent);
            });
    }
}

public static class CssFileExtensions
{
    public static CssFile Add(this CssFile cssFile, CssFragment cssFragment)
    {
        return cssFile.Add(resolver => cssFragment);
    }

    public static CssFile Add(this CssFile cssFile, string fragmentId, System.Action<StylesheetBuilder> buildFragment)
    {
        cssFile.Add(resolver =>
        {
            var stylesheetBuilder = new StylesheetBuilder(resolver);
            buildFragment(stylesheetBuilder);
            return new CssFragment(
                fragmentId,
                new List<CssRule>() { stylesheetBuilder.Rule },
                new List<IDependency>());
        });
        return cssFile;
    }

    public static CssFile Add(this CssFile cssFile, System.Func<StylesheetBuilder, string> buildFragment)
    {
        cssFile.Add(resolver =>
        {
            var stylesheetBuilder = new StylesheetBuilder(resolver);
            var fragmentId = buildFragment(stylesheetBuilder);
            return new CssFragment(
                fragmentId,
                new List<CssRule>() { stylesheetBuilder.Rule },
                new List<IDependency>());
        });
        return cssFile;
    }
}
