namespace Metapsi;

public interface IDependencyResolver
{
    IResourceContent GetResolvingResource(IDependency dependency);
}
