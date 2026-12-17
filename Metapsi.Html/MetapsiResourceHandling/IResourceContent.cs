using Metapsi.Html;
using System.IO;
using System.Threading.Tasks;

namespace Metapsi;

/// <summary>
/// The source of actual HTTP content
/// </summary>
public interface IResourceContent : IHasDependencyRequirements, IProvidesDependencies
{
    string Package { get; }
    string FileName { get; }

    string GetVersion(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher);

    Task WriteAsync(Stream stream, ResourceBuilderOptions options);
}
