namespace Metapsi
{
    /// <summary>
    /// Builders that can ask for resource paths
    /// </summary>
    public interface ICanRequestResourcePath
    {
        /// <summary>
        /// Resolves a path. Could be for js or css or img src or anything
        /// </summary>
        /// <param name="resource"></param>
        /// <returns></returns>
        string ResolvePath(ResourceIdentifier resource);
    }
}