using System.Collections.Generic;

namespace Metapsi;

internal class RequiredDependenciesTracker
{
    private readonly List<IDependency> requiredDependencies = new List<IDependency>();

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependencies;

    public void Require(IDependency dependency)
    {
        if (!requiredDependencies.Contains(dependency))
        {
            this.requiredDependencies.Add(dependency);
        }
    }
}
