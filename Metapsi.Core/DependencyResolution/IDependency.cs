using Metapsi.Html;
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
