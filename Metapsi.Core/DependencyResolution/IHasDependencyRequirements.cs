using System.Collections.Generic;

namespace Metapsi;

public interface IHasDependencyRequirements
{
    IReadOnlyList<IDependency> RequiredDependencies { get; }
}
