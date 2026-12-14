using Metapsi.Syntax;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
//using System.Text.Json;

namespace Metapsi.Html;

public class DeleteMe
{

}

//public class VersionsRepository
//{
//    private readonly ConcurrentDictionary<string, string> frozenVersions = new ConcurrentDictionary<string, string>();

//    public void FreezeVersion(ResourceIdentifier resource, string version)
//    {
//        this.frozenVersions[WebResourceBuilder.CreateId(resource.Package, resource.FileName)] = version;
//    }

//    public bool TryGetVersion(string package, string fileName, out string version)
//    {
//        if (this.frozenVersions.TryGetValue(WebResourceBuilder.CreateId(package, fileName), out string local))
//        {
//            version = local;
//            return true;
//        }
//        version = string.Empty;
//        return false;
//    }
//}

///// <summary>
///// Used for generating outside of a web server environment, eg a console project
///// </summary>
//internal class FixedPathsResourceResolver : IResourceResolver
//{
//    private readonly WebResourceProvider provider;
//    //private readonly VersionsRepository versionsRepository;

//    internal string Prefix { get; set; } = "resource";
//    public IJsonSerializer JsonSerializer { get; }

//    public IResourceRepository Repository => provider;

//    internal FixedPathsResourceResolver(
//        Metapsi.IJsonSerializer jsonSerializer,
//        WebResourceProvider provider
//        //VersionsRepository versionsRepository
//        )
//    {
//        JsonSerializer = jsonSerializer;
//        this.provider = provider;
//        //this.versionsRepository = versionsRepository;
//    }

//    public bool TryResolveDependencyResource(string dependencyId, out IResourceContent resource)
//    {
//        if (this.provider.TryGetByDependencyId(dependencyId, out IResourceContent local))
//        {
//            resource = local;
//            return true;
//        }
//        resource = null;
//        return false;
//    }

//    public string ResolvePath(ResourceIdentifier resource)
//    {
//        throw new NotImplementedException();

//        //if (!this.versionsRepository.TryGetVersion(resource.Package, resource.FileName, out var version))
//        //{
//        //    var webResourceBuilder = this.provider.GetWebResourceBuilder(resource.Package, resource.FileName);
//        //    var webResource = webResourceBuilder.BuildResource(new WebResourceProvider.ResourceOptions(
//        //        this,
//        //        this.JsonSerializer,
//        //        new ToJavaScriptOptions(),
//        //        new ToCssOptions()));
//        //    version = webResource.Version;
//        //    if (!webResourceBuilder.ReloadEnabled)
//        //    {
//        //        this.versionsRepository.FreezeVersion(resource, version);
//        //    }
//        //}

//        //return $"/{Prefix.Trim('/')}/{resource.Package}/{version}/{resource.FileName}";
//    }
//}

//public partial class WebResourceProvider : IResourceRepository
//{


//    // resourceId => WebResourceBuilder
//    //private readonly Dictionary<string, WebResourceBuilder> resourceBuilders = new();
//    // resourceId(package,fileName) => version
//    //private readonly Dictionary<string, IResourceContent> byDependencyId = new Dictionary<string, IResourceContent>();

//    public WebResourceProvider(
//        Metapsi.IJsonSerializer jsonSerializer,
//        Metapsi.IHasher hasher)
//    {
//        JsonSerializer = jsonSerializer;
//        Hasher = hasher;
//    }

//    /// <summary>
//    /// Used when the HTML resources are not resolved by the web server (for example, a console project that generates static files)
//    /// </summary>
//    public string FallbackResourcePathPrefix { get; set; } = "resource";
//    public IJsonSerializer JsonSerializer { get; }
//    public IHasher Hasher { get; }

//    //private readonly VersionsRepository FixedPathsVersionsRepository = new VersionsRepository();

//    public IResourceResolver GetFixedPathsResourceResolver(Metapsi.IJsonSerializer jsonSerializer)
//    {
//        var resourceResolver = new FixedPathsResourceResolver(jsonSerializer, this)
//        {
//            Prefix = this.FallbackResourcePathPrefix
//        };
//        return resourceResolver;
//    }

//    private readonly List<IResourceContent> resources = new List<IResourceContent>();

//    public void Register(IResourceContent resourceContent)
//    {
//        this.resources.Add(resourceContent);
//    }

//    public IResourceContent GetResourceContent(ResourceIdentifier resourceIdentifier)
//    {
//        return this.resources.SingleOrDefault(x => x.Package == resourceIdentifier.Package && x.FileName == resourceIdentifier.FileName);
//    }

//    //public void Register(IResourceContent resource, Func<WebResourceProvider.ResourceOptions, WebResource> build, bool reloadEnabled)
//    //{
//    //    if (this.resourceBuilders.TryGetValue(resource.GetId(), out var existingResource))
//    //    {
//    //        if (existingResource.Resource != resource)
//    //        {
//    //            // Throw if they are actually different
//    //            throw new System.Exception($"Resource {resource.Package} {resource.FileName} is already registered!");
//    //        }
//    //        // If it's the exact same one, it's already registered, just move on
//    //    }
//    //    else
//    //    {
//    //        this.resourceBuilders[resource.GetId()] = new WebResourceBuilder(
//    //            resource,
//    //            build,
//    //            reloadEnabled);

//    //        if (resource is IProvidesDependencies)
//    //        {
//    //            var dependencyProvider = resource as IProvidesDependencies;
//    //            foreach (var dependency in dependencyProvider.ProvidedDependencies)
//    //            {
//    //                byDependencyId[dependency.GetDependencyId(this.JsonSerializer, this.Hasher)] = resource;
//    //            }
//    //        }
//    //    }
//    //}

//    //public WebResourceBuilder GetWebResourceBuilder(string package, string fileName)
//    //{
//    //    if (resourceBuilders.TryGetValue(WebResourceBuilder.CreateId(package, fileName), out var webResourceBuilder))
//    //    {
//    //        return webResourceBuilder;
//    //    }

//    //    return null;
//    //}

//    public bool TryGetByDependencyId(string dependencyId, out IResourceContent resource)
//    {
//        foreach(var resourceContent in this.resources)
//        {
//            if(resourceContent.ProvidedDependencies.Any(x=>x.GetDependencyId(this.JsonSerializer, this.Hasher) == dependencyId))
//            {
//                resource = resourceContent;
//                return true;
//            }
//        }
//        resource = null;
//        return false;
//        //return byDependencyId.TryGetValue(dependencyId, out resource);
//    }

//    public static void AutoRegisterModules(WebResourceProvider webResourceProvider)
//    {
//        HashSet<System.Reflection.AssemblyName> allAssemblyNames = new HashSet<System.Reflection.AssemblyName>();

//        var allReferencedAssemblies = GetReferencedCustomAssemblies(allAssemblyNames, System.Reflection.Assembly.GetEntryAssembly());
//        Console.WriteLine(allReferencedAssemblies.Count);

//        var autoRegisterTypes = allReferencedAssemblies.ToList().FindAllTypesImplementing<IAutoRegisterPackage>();

//        foreach (var autoRegisterType in autoRegisterTypes)
//        {
//            var autoRegisterInstance = System.Activator.CreateInstance(autoRegisterType) as IAutoRegisterPackage;
//            autoRegisterInstance.Register(webResourceProvider);
//        }
//    }

//    private static HashSet<Assembly> GetReferencedCustomAssemblies(HashSet<System.Reflection.AssemblyName> knownNames, System.Reflection.Assembly fromAssembly)
//    {
//        HashSet<Assembly> loaddedAssemblies = new HashSet<Assembly>();
//        if (loaddedAssemblies.Add(fromAssembly))
//        {

//            var referencedAssemblyNames = fromAssembly.GetReferencedAssemblies();
//            foreach (var assemblyName in referencedAssemblyNames)
//            {
//                if (assemblyName.Name.StartsWith("Microsoft."))
//                    continue;

//                if (assemblyName.Name.StartsWith("System."))
//                    continue;

//                if (knownNames.Add(assemblyName))
//                {
//                    var assembly = System.Reflection.Assembly.Load(assemblyName);
//                    var deeper = GetReferencedCustomAssemblies(knownNames, assembly);
//                    foreach (var innerAssembly in deeper)
//                    {
//                        loaddedAssemblies.Add(innerAssembly);
//                    }
//                }
//            }
//        }

//        return loaddedAssemblies;
//    }
//}
