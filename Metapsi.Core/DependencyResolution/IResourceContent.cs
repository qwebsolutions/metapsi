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

public static class StreamExtensions
{
    public static async Task WriteStringAsync(this Stream stream, string content)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(content);
        await stream.WriteAsync(bytes, 0, bytes.Length);
        await stream.FlushAsync();
    }
}
