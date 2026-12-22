using Metapsi.Html;
using System;
using System.Collections.Generic;

namespace Metapsi;

public class JsFragment : IDependency
{
    public string DependencyId { get; }
    public Metapsi.Syntax.Module Module { get; }
    public IReadOnlyList<IDependency> RequiredDependencies { get; }

    public JsFragment(string dependencyId, Metapsi.Syntax.Module module, IReadOnlyList<IDependency> requiredDependencies)
    {
        this.DependencyId = dependencyId;
        this.Module = module;
        this.RequiredDependencies = requiredDependencies;
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(b.ResourcePathResolver, this.DependencyId);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(resolvingResource.ResourceIdentifier);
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
            var tag = b.Tag(
                "script",
                b =>
                {
                    b.SetAttribute("type", "module");
                },
                new JsModuleNode()
                {
                    Module = this.Module
                });
            return new Metapsi.DependencyImport(
                tag,
                this.RequiredDependencies,
                new List<IDependency>() { this });
        }
    }
}