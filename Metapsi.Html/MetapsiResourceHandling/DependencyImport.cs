//using System.Text.Json;

using System.Collections.Generic;

namespace Metapsi.Html;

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
