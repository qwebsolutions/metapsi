namespace Metapsi;

/// <summary>
/// The WEB HOST provided resolver. It's not the document that resolves the path, it's the environment
/// </summary>
public interface IResourcePathResolver
{
    string ResolvePath(ResourceIdentifier resource);
}
