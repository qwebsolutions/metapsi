namespace Metapsi;

/// <summary>
/// Builders that can raise logical requirements as IDependency
/// </summary>
public interface ICanRequireDependency
{
    IResourcePathResolver ResourcePathResolver { get; }
    IHasher Hasher { get; }

    /// <summary>
    /// Ensures that some resource exists, for example CSS stylesheet, JavaScript module, CSS class
    /// </summary>
    /// <param name="dependency"></param>
    void Require(IDependency dependency);
}

public static class RequiredDependenciesExtension
{
    public static void RequireAll(this ICanRequireDependency canRequireDependency, IHasDependencyRequirements hasDependencyRequirements)
    {
        if (hasDependencyRequirements == null)
            return;

        foreach (var dependency in hasDependencyRequirements.RequiredDependencies)
        {
            canRequireDependency.Require(dependency);
        }
    }
}