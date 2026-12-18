using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace Metapsi;

public class EmbeddedResource : IResourceContent
{
    private EmbeddedResource(EmbeddedFileReference embeddedFile, string version)
    {
        this.EmbeddedFile = embeddedFile;
        this.Version = version;
        this.Package = embeddedFile.Assembly.GetName().Name;
        this.FileName = this.EmbeddedFile.LogicalName;
    }

    public EmbeddedFileReference EmbeddedFile { get; }
    public string Version { get; }
    public string Package { get; }
    public string FileName { get; }

    //public IReadOnlyList<IDependency> ResolvesDependencies => new List<IDependency>();

    public IReadOnlyList<IDependency> RequiredDependencies => new List<IDependency>();

    public IReadOnlyList<IDependency> ProvidedDependencies => new List<IDependency>();

    public static ResourceIdentifier Identifier(Assembly assembly, string version, string logicalName)
    {
        return new ResourceIdentifier(assembly.GetName().Name, version, logicalName);
    }

    public static EmbeddedResource Versioned(Assembly assembly, string version, string logicalName)
    {
        var embeddedFile = new EmbeddedFileReference(assembly, logicalName);
        return new EmbeddedResource(embeddedFile, version);
    }

    public static EmbeddedResource Hashed(Assembly assembly, string logicalName, IHasher hasher)
    {
        var embeddedFile = new EmbeddedFileReference(assembly, logicalName);
        using var sourceStream = assembly.GetManifestResourceStream(logicalName);
        if (sourceStream == null)
        {
            throw new InvalidOperationException($"Embedded file not found: {logicalName}");
        }
        using var ms = new MemoryStream();
        sourceStream.CopyTo(ms);
        var content = ms.ToArray();
        var hash = hasher.Hash(content);
        return EmbeddedResource.Versioned(assembly, hash, logicalName);
    }

    public string GetVersion(IResourcePathResolver resolver, IJsonSerializer serializer, IHasher hasher)
    {
        // Embedded resources cannot hot-reload, so they are always initialized with a fixed version or hash

        return this.Version;
    }

    public async Task WriteAsync(Stream stream, ResourceBuilderOptions _)
    {
        await EmbeddedFile.WriteAsync(stream);
    }

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        return new ResourceContent(
            new ResourceIdentifier(this.Package, this.Version, this.FileName),
            new List<IDependency>(),
            new List<IDependency>(),
            EmbeddedFile.WriteAsync);
    }
}