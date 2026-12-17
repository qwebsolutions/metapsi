using Metapsi.Html;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Metapsi;

/// <summary>
/// A logical requirement that makes the HTML document render correctly. Dependency types are differentiated by their resulting import HTML tags
/// </summary>
public interface IDependency
{
    /// <summary>
    /// The ID of the dependency instance. Must be unique so we know if it's already resolved or not
    /// </summary>
    string DependencyId { get; }

    DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver);
}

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

/// <summary>
/// Builders that can raise logical requirements as IDependency
/// </summary>
public interface ICanRequireDependency
{
    /// <summary>
    /// Ensures that some resource exists, for example CSS stylesheet, JavaScript module, CSS class
    /// </summary>
    /// <param name="dependency"></param>
    void Require(IDependency dependency);
}

public interface IHasDependencyRequirements
{
    //void Require(IDependency dependency);
    IReadOnlyList<IDependency> RequiredDependencies { get; }
}

public interface IProvidesDependencies
{
    IReadOnlyList<IDependency> ProvidedDependencies { get; }
}
