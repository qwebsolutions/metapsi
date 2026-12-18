using Metapsi.Html;
using System;
using System.Collections.Generic;

namespace Metapsi;

public class JsFragment : IDependency, IHasDependencyRequirements
{
    public string DependencyId { get; }
    public Action<ModuleBuilder> Builder { get; }

    private readonly Lazy<IReadOnlyList<IDependency>> requiredDependencies;

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies.Value;

    public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>() { this };

    public JsFragment(string dependencyId, Action<ModuleBuilder> build)
    {
        this.DependencyId = dependencyId;
        this.Builder = build;
        this.requiredDependencies = new Lazy<IReadOnlyList<IDependency>>(() =>
        {
            var moduleBuilder = new ModuleBuilder(IdentityResolver.Instance);
            this.Builder(moduleBuilder);
            return moduleBuilder.RequiredDependencies;
        });
    }

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        // Whose dependencies? Is the fragment different from a module?
        throw new NotImplementedException();
        return this.DependencyId;
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(this);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(new ResourceIdentifier(resolvingResource.Package, ResourceIdentifier.DynamicVersion, resolvingResource.FileName));
            var tag = b.Tag(
                "script",
                b =>
                {
                    b.SetAttribute("type", "module");
                    b.SetAttribute("src", path);
                });
            return new Metapsi.DependencyImport(tag, resolvingResource.RequiredDependencies, resolvingResource.ProvidedDependencies);
        }
        else
        {
            ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourceResolver);
            this.Builder(moduleBuilder);
            var tag = b.Tag(
                "script",
                b =>
                {
                    b.SetAttribute("type", "module");
                },
                new JsModuleNode()
                {
                    Module = moduleBuilder.Module
                });
            return new Metapsi.DependencyImport(
                tag,
                moduleBuilder.RequiredDependencies,
                new List<IDependency>() { this });
        }
    }
}