using System.Collections.Generic;

namespace Metapsi;

/// <summary>
/// A logical requirement that makes the HTML document render correctly. Dependency types are differentiated by their resulting import HTML tags
/// </summary>
public interface IDependency
{
    /// <summary>
    /// The ID of the dependency instance. Must be unique so we know if it's already resolved or not
    /// </summary>
    string GetDependencyId(IJsonSerializer serializer, IHasher hasher);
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

/// <summary>
/// A reference to a web asset
/// </summary>
public interface IResource
{
    string Package { get; }
    string FileName { get; }
}

public class ResourceIdentifier
{
    public ResourceIdentifier(string package, string version, string fileName)
    {
        this.Package = package;
        this.Version = version;
        this.FileName = fileName;
    }

    public string Package { get; }
    public string Version { get; }
    public string FileName { get; }

    public const string DynamicVersion = "@dynamic";
}

public interface IResourceRepository
{
    bool TryGetByDependencyId(string dependencyId, out IResource resource);
}