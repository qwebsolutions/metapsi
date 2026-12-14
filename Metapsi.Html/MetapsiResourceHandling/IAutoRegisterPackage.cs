//using System.Text.Json;

using System.Collections.Generic;

namespace Metapsi.Html;

public interface IAutoRegisterPackage
{
    void Register(ResourceRepository webResourceProvider);
}

public class DependencyImport : IInlineImport, IHasDependencyRequirements, IProvidesDependencies
{
    public DependencyImport(IEnumerable<IDependency> requiredDependencies, IEnumerable<IDependency> providedDependencies, System.Action<HtmlBuilder> import)
    {
        this.RequiredDependencies = new List<IDependency>(requiredDependencies);
        this.ProvidedDependencies = new List<IDependency>(providedDependencies);
        this.import = import;
    }

    public IReadOnlyList<IDependency> RequiredDependencies { get; }

    public IReadOnlyList<IDependency> ProvidedDependencies { get; }

    private System.Action<HtmlBuilder> import { get; }

    public void Import(HtmlBuilder b)
    {
        import(b);
    }
}

public interface IDependencyResolver
{
    IInlineImport GetImport(IDependency dependency);
}

public class DependencyResolver : IDependencyResolver
{
    private readonly ResourceRepository resourceRepository;

    public DependencyResolver(ResourceRepository resourceRepository)
    {
        this.resourceRepository = resourceRepository;
    }

    public IInlineImport GetImport(IDependency dependency)
    {
        var dependencyId = dependency.GetDependencyId(resourceRepository.JsonSerializer, resourceRepository.Hasher);
        if (resourceRepository.TryGetByDependencyId(dependencyId, out IResourceContent resourceContent))
        {
            if (resourceContent is IInlineImport inlineImport)
            {
                return inlineImport;
            }
            else throw new System.Exception("Dependency resolves to a resource that cannot be imported");
        }
        else
        {
            if(dependency is IInlineImport inlineImport)
            {
                return inlineImport;
            }
            else throw new System.Exception("Dependency cannot be imported");
        }
    }
}
