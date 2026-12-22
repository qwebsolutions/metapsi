namespace Metapsi;

public interface IDependencyResolver
{
    ResourceContent GetResolvingResource(IResourcePathResolver resourcePathResolver, string dependencyId);
}
