using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public partial class ResourceRepository : IDependencyResolver
{
    public IJsonSerializer JsonSerializer { get; }
    public IHasher Hasher { get; }

    private readonly List<IResourceContent> registeredResources = new List<IResourceContent>();

    public ResourceRepository(
        Metapsi.IJsonSerializer jsonSerializer,
        Metapsi.IHasher hasher)
    {
        JsonSerializer = jsonSerializer;
        Hasher = hasher;
    }

    public bool TryGetByDependencyId(string dependencyId, out IResourceContent resource)
    {
        foreach (var resourceContent in this.registeredResources)
        {
            if (resourceContent.ProvidedDependencies.Any(x => x.DependencyId == dependencyId))
            {
                resource = resourceContent;
                return true;
            }
        }
        resource = null;
        return false;
    }

    public void Register(IResourceContent resourceContent)
    {
        this.registeredResources.Add(resourceContent);
    }

    public string ResolveVersion(ResourceIdentifier resourceIdentifier)
    {
        if (resourceIdentifier.Version == ResourceIdentifier.DynamicVersion)
        {
            var resourceContent = GetResourceContent(resourceIdentifier);
            if(resourceContent == null)
            {
                return string.Empty;
            }
            var version = resourceContent.GetVersion(IdentityResolver.Instance , this.JsonSerializer, this.Hasher);
            return version;
            //return new ResourceIdentifier(resourceIdentifier.Package, version, resourceIdentifier.FileName);
        }
        else return resourceIdentifier.Version;
    }

    public IResourceContent GetResourceContent(ResourceIdentifier resourceIdentifier)
    {
        return this.registeredResources.SingleOrDefault(x => x.Package == resourceIdentifier.Package && x.FileName == resourceIdentifier.FileName);
    }

    public HtmlBuilder GetHtmlBuilder(IResourcePathResolver resourcePathResolver)
    {
        var htmlBuilder = new HtmlBuilder(resourcePathResolver);

        return htmlBuilder;
    }

    public IResourceContent GetResolvingResource(IDependency dependency)
    {
        if(this.TryGetByDependencyId(dependency.DependencyId, out IResourceContent resource))
        {
            return resource;
        }
        return null;
    }
}

public static class ResourceRepositoryExtensions
{
    public static void AutoRegisterModules(this ResourceRepository webResourceProvider)
    {
        HashSet<System.Reflection.AssemblyName> allAssemblyNames = new HashSet<System.Reflection.AssemblyName>();

        var allReferencedAssemblies = GetReferencedCustomAssemblies(allAssemblyNames, System.Reflection.Assembly.GetEntryAssembly());

        var autoRegisterTypes = allReferencedAssemblies.ToList().FindAllTypesImplementing<IAutoRegisterPackage>();

        foreach (var autoRegisterType in autoRegisterTypes)
        {
            var autoRegisterInstance = System.Activator.CreateInstance(autoRegisterType) as IAutoRegisterPackage;
            autoRegisterInstance.Register(webResourceProvider);
        }
    }

    private static HashSet<System.Reflection.Assembly> GetReferencedCustomAssemblies(HashSet<System.Reflection.AssemblyName> knownNames, System.Reflection.Assembly fromAssembly)
    {
        HashSet<System.Reflection.Assembly> loaddedAssemblies = new HashSet<System.Reflection.Assembly>();
        if (loaddedAssemblies.Add(fromAssembly))
        {
            var referencedAssemblyNames = fromAssembly.GetReferencedAssemblies();
            foreach (var assemblyName in referencedAssemblyNames)
            {
                if (assemblyName.Name.StartsWith("Microsoft."))
                    continue;

                if (assemblyName.Name.StartsWith("System."))
                    continue;

                if (knownNames.Add(assemblyName))
                {
                    var assembly = System.Reflection.Assembly.Load(assemblyName);
                    var deeper = GetReferencedCustomAssemblies(knownNames, assembly);
                    foreach (var innerAssembly in deeper)
                    {
                        loaddedAssemblies.Add(innerAssembly);
                    }
                }
            }
        }

        return loaddedAssemblies;
    }
}
