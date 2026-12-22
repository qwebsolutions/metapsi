using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using Metapsi.Syntax;

namespace Metapsi;

public class JsModuleFile : IResourceContent
{
    public JsModuleFile(string package, string moduleName)
    {
        this.Package = package;
        this.ModuleName = moduleName;
        var lowercaseName = this.ModuleName.ToLowerInvariant();
        if (!lowercaseName.EndsWith(".js"))
        {
            lowercaseName += ".js";
        }
        this.FileName = lowercaseName;
    }

    public string ModuleName { get; }

    public List<System.Func<ModuleBuilder, JsFragment>> BuildFragments { get; } = new();

    public string FileName { get; }

    public string Package { get; }

    public JsModuleFile Add(System.Func<ModuleBuilder, JsFragment> buildJsFragment)
    {
        this.BuildFragments.Add(buildJsFragment);
        return this;
    }

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        List<IDependency> providedDependencies = new List<IDependency>();
        var moduleBuilder = new ModuleBuilder(resourcePathResolver, hasher);
        foreach (var build in this.BuildFragments)
        {
            var jsFragment = build(moduleBuilder);
            providedDependencies.Add(jsFragment);
        }

        var jsContent = moduleBuilder.Module.ToJs(serializer, options.ToJavaScriptOptions);

        var version = hasher.Hash(jsContent);

        return new ResourceContent(
            new ResourceIdentifier(this.Package, version, this.FileName),
            moduleBuilder.RequiredDependencies,
            providedDependencies,
            async (stream) =>
            {
                await stream.WriteStringAsync(jsContent);
            });
    }
}
