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
        //this.BuildModule = buildModule;
        var lowercaseName = this.ModuleName.ToLowerInvariant();
        if (!lowercaseName.EndsWith(".js"))
        {
            lowercaseName += ".js";
        }
        this.FileName = lowercaseName;
    }

    public string ModuleName { get; }

    public List<JsFragment> Fragments { get; } = new List<JsFragment>();

    public string FileName { get; }

    public string ResourceId => FileName;

    public IReadOnlyList<IDependency> RequiredDependencies => this.Fragments.SelectMany(x => x.RequiredDependencies).ToList();
    public IReadOnlyList<IDependency> ProvidedDependencies => Fragments;

    public string Package { get; }

    public JsModuleFile Add(JsFragment jsFragment)
    {
        if (!Fragments.Any(x => x.DependencyId == jsFragment.DependencyId))
        {
            this.Fragments.Add(jsFragment);
        }

        return this;
    }

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var moduleBuilder = new ModuleBuilder(resourcePathResolver);
        foreach (var fragment in Fragments)
        {
            fragment.Builder(moduleBuilder);
        }

        var jsContent = moduleBuilder.Module.ToJs(serializer, options.ToJavaScriptOptions);

        var version = hasher.Hash(jsContent);

        return new ResourceContent(
            new ResourceIdentifier(this.Package, version, this.FileName),
            moduleBuilder.RequiredDependencies,
            this.ProvidedDependencies,
            async (stream) =>
            {
                await stream.WriteStringAsync(jsContent);
            });
    }

    public string GetVersion(IResourcePathResolver resourceResolver, IJsonSerializer serializer, IHasher hasher)
    {
        var content = ToJs(resourceResolver, serializer, new ToJavaScriptOptions());
        return hasher.Hash(content);
    }

    //public void Import(HtmlBuilder b)
    //{
    //    var scriptPath = b.ResolvePath(new ResourceIdentifier(this.Package, ResourceIdentifier.DynamicVersion, this.FileName));
    //    b.HeadAppend(
    //        b.HtmlScript(
    //            b =>
    //            {
    //                b.SetTypeModule();
    //                b.SetSrc(scriptPath);
    //            }));
    //}

    public string ToJs(IResourcePathResolver resourceResolver, Metapsi.IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        var module = ModuleBuilder.New(resourceResolver, b =>
        {
            foreach (var fragment in Fragments)
            {
                fragment.Builder(b);
            }
        });
        var content = module.ToJs(jsonSerializer, options);
        return content;
    }

    public async Task WriteAsync(Stream stream, ResourceBuilderOptions options)
    {
        var content = this.ToJs(options.ResourceResolver, options.JsonSerializer, options.ToJavaScriptOptions);
        await stream.WriteStringAsync(content);
    }
}
