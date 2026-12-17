using System;
using Metapsi.Syntax;
using System.Collections.Generic;

namespace Metapsi.Html;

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

    //void IInlineImport.Import(HtmlBuilder b)
    //{
    //    var resource = b.DependencyResolver.GetResolvingResource(this);
    //    if (resource == null)
    //    {
    //        b.HeadAppend(b.HtmlScriptModule(this.Builder));
    //    }
    //    else
    //    {
    //        var path = b.ResolvePath(new ResourceIdentifier(resource.Package, ResourceIdentifier.DynamicVersion, resource.FileName));
    //        b.HeadAppend(b.HtmlScript(
    //            b =>
    //            {
    //                b.SetTypeModule();
    //                b.SetSrc(path);
    //            }));
    //    }
    //}

    public string GetDependencyId(IJsonSerializer serializer, IHasher hasher)
    {
        return this.DependencyId;
    }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var resolvingResource = dependencyResolver.GetResolvingResource(this);
        if (resolvingResource != null)
        {
            var path = b.ResolvePath(new ResourceIdentifier(resolvingResource.Package, ResourceIdentifier.DynamicVersion, resolvingResource.FileName));
            var tag = b.HtmlScript(
                b =>
                {
                    b.SetTypeModule();
                    b.SetSrc(path);
                });
            return new Metapsi.DependencyImport(tag, resolvingResource.RequiredDependencies, resolvingResource.ProvidedDependencies);
        }
        else
        {
            return new Metapsi.DependencyImport(
                b.HtmlScriptModule(this.Builder),
                this.RequiredDependencies,
                new List<IDependency>() { this });
        }
    }
}