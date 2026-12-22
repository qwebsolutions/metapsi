using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi;

public partial class ResourceRepository
{
    public IJsonSerializer JsonSerializer { get; }
    public IHasher Hasher { get; }

    private Dictionary<string, Func<IResourcePathResolver, ResourceBuilderOptions, ResourceContent>> getResourceContent = new();

    public ResourceRepository(
        Metapsi.IJsonSerializer jsonSerializer,
        Metapsi.IHasher hasher)
    {
        JsonSerializer = jsonSerializer;
        Hasher = hasher;
    }

    public void Register(IResourceContent resourceContent)
    {
        this.Register(resourceContent, false);
    }

    public void Register(IResourceContent resourceContent, bool enableReload)
    {
        var key = GetKey(resourceContent);
        if (getResourceContent.ContainsKey(key))
        {
            throw new Exception($"Resource {key} is already registered");
        }
        if (enableReload)
        {
            this.getResourceContent.Add(key, (resourcePathResolver, options) => resourceContent.GetContent(resourcePathResolver, this.JsonSerializer, this.Hasher, options));
        }
        else
        {
            ResourceContent content = null;
            this.getResourceContent.Add(key, (resourcePathResolver, options) =>
            {
                if (content == null)
                {
                    content = resourceContent.GetContent(resourcePathResolver, this.JsonSerializer, this.Hasher, options);
                }
                return content;
            });
        }
    }

    private static string GetKey(IResourceContent resourceContent)
    {
        return $"{resourceContent.Package}-{resourceContent.FileName}";
    }

    //public string ResolveVersion(IResourcePathResolver resourcePathResolver, ResourceIdentifier resourceIdentifier)
    //{
    //    if (resourceIdentifier.Version == ResourceIdentifier.DynamicVersion)
    //    {
    //        var resourceContent = GetResourceContent(resourcePathResolver, resourceIdentifier);
    //        if (resourceContent == null)
    //        {
    //            return string.Empty;
    //        }
    //        return resourceContent.ResourceIdentifier.Version;
    //        //var version = resourceContent.GetVersion(IdentityResolver.Instance , this.JsonSerializer, this.Hasher);
    //        //return version;
    //        //return new ResourceIdentifier(resourceIdentifier.Package, version, resourceIdentifier.FileName);
    //    }
    //    else return resourceIdentifier.Version;
    //}

    public ResourceContent GetResourceContent(IResourcePathResolver resourcePathResolver, ResourceBuilderOptions options, ResourceIdentifier resourceIdentifier)
    {
        var identifierKey = $"{resourceIdentifier.Package}-{resourceIdentifier.FileName}";

        if (getResourceContent.TryGetValue(identifierKey, out var getContentFn))
        {
            return getContentFn(resourcePathResolver, options);
        }

        return null;

        //foreach (var getResourceContentFn in getResourceContent)
        //{
        //    var resourceContent = getResourceContentFn(resourcePathResolver, options);
        //    if (resourceContent.ResourceIdentifier.Package == resourceIdentifier.Package && resourceContent.ResourceIdentifier.FileName == resourceIdentifier.FileName)
        //    {
        //        return resourceContent;
        //    }
        //}

        //return null;
        //return this.getResourceContent.Select(x=>).SingleOrDefault(grcFn =>
        //{
        //    var x = grcFn().ResourceIdentifier;
        //    return x.Package == resourceIdentifier.Package && x.FileName == resourceIdentifier.FileName;
        //});
    }

    public ResourceContent GetResolvingResource(IResourcePathResolver resourcePathResolver, ResourceBuilderOptions resourceBuilderOptions, string dependencyId)
    {
        foreach (var resourceContentFn in this.getResourceContent.Values)
        {
            var resourceContent = resourceContentFn(resourcePathResolver, resourceBuilderOptions);
            // If it matches by reference then we're sure it's the one
            //if (resourceContent.ProvidedDependencies.Contains(dependency))
            //{
            //    return resourceContent;
            //}

            if (resourceContent.ProvidedDependencies.Any(x => x.DependencyId == dependencyId))
            {
                return resourceContent;
            }
        }

        return null;
    }

    public HtmlBuilder GetHtmlBuilder(IResourcePathResolver resourcePathResolver)
    {
        var htmlBuilder = new HtmlBuilder(resourcePathResolver, this.Hasher);

        return htmlBuilder;
    }

    public DependencyResolver GetDependencyResolver(ResourceBuilderOptions resourceBuilderOptions)
    {
        return new DependencyResolver(this, resourceBuilderOptions);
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
