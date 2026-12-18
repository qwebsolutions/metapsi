using System.Collections.Generic;

namespace Metapsi;

public interface IProvidesDependencies
{
    IReadOnlyList<IDependency> ProvidedDependencies { get; }
}
