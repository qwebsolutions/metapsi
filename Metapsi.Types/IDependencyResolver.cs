//using System.Text.Json;

namespace Metapsi.Html;

public interface IDependencyResolver
{
    IInlineImport GetImport(IDependency dependency);
    IResourceContent GetResolvingResource(IDependency dependency);
}
