using Metapsi.Html;
using System.Collections.Generic;

namespace Metapsi;

public class DependencyImport: IHasDependencyRequirements, IProvidesDependencies
{
    public DependencyImport(IHtmlNode importTag, IReadOnlyList<IDependency> requiredDependencies, IReadOnlyList<IDependency> providedDependencies)
    {
        ImportTag = importTag;
        RequiredDependencies = requiredDependencies;
        ProvidedDependencies = providedDependencies;
    }

    public IHtmlNode ImportTag { get; set; }
    public IReadOnlyList<IDependency> RequiredDependencies { get; }
    public IReadOnlyList<IDependency> ProvidedDependencies { get; }
}
