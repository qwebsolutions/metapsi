using System;
using System.Collections.Generic;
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

    ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options);
}

public class ResourceContent : IHasDependencyRequirements, IProvidesDependencies
{
    public ResourceContent(
        ResourceIdentifier resourceIdentifier,
        IReadOnlyList<IDependency> requiresDependencies,
        IReadOnlyList<IDependency> providesDependencies,
        Func<Stream, Task> writeAsync)
    {
        this.ResourceIdentifier = resourceIdentifier;
        this.RequiredDependencies = requiresDependencies;
        this.ProvidedDependencies = providesDependencies;
        this.WriteAsync = writeAsync;
    }

    public ResourceIdentifier ResourceIdentifier { get; }
    public Func<Stream, Task> WriteAsync { get; }

    public IReadOnlyList<IDependency> ProvidedDependencies { get; }

    public IReadOnlyList<IDependency> RequiredDependencies { get; }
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
