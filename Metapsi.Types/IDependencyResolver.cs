//using System.Text.Json;

namespace Metapsi.Html;

public interface IDependencyResolver
{
    IResourceContent GetResolvingResource(IDependency dependency);
}
