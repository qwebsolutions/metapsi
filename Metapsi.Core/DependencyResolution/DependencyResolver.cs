namespace Metapsi;

public class DependencyResolver : IDependencyResolver
{
    private readonly ResourceRepository resourceRepository;
    private readonly ResourceBuilderOptions resourceBuilderOptions;

    public DependencyResolver(ResourceRepository resourceRepository, ResourceBuilderOptions resourceBuilderOptions)
    {
        this.resourceRepository = resourceRepository;
        this.resourceBuilderOptions = resourceBuilderOptions;
    }

    public ResourceContent GetResolvingResource(IResourcePathResolver resourcePathResolver, string dependencyId)
    {
        return this.resourceRepository.GetResolvingResource(resourcePathResolver, this.resourceBuilderOptions, dependencyId);
    }
}
