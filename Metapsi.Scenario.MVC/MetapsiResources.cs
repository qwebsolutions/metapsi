using Metapsi.Html;
using Metapsi.Web;
using System;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Metapsi.Scenario.MVC
{
    public class MetapsiResourceController : Controller
    {
        public async Task Resource(string package, string version, string fileName)
        {
            var resourcePathResolver = new MvcResourceResolver(Url);
            var resourceWriter = new DirectResourceWriter(MvcApplication.WebResources);
            await resourceWriter.WriteAsync(
                new CfHttpResponse(System.Web.HttpContext.Current.Response),
                resourcePathResolver,
                new ResourceIdentifier(package, version, fileName),
                resourcePathResolver.GetResourceOptions());
        }
    }

    public class MvcResourceResolver : Metapsi.IResourcePathResolver
    {
        private static readonly Metapsi.IJsonSerializer JsonSerializer = new NewtonsoftJsonSerializer();

        private readonly UrlHelper url;

        public MvcResourceResolver(UrlHelper url)
        {
            this.url = url;
        }

        //public bool TryResolveDependencyResource(string dependencyId, out Metapsi.IResource resource)
        //{
        //    return WebResourceProvider.Default.TryGetByDependencyId(dependencyId, out resource);
        //}

        public string ResolvePath(ResourceIdentifier resource)
        {
            //if (!VersionsRepository.TryGetVersion(resource.Package, resource.FileName, out var version))
            //{
            //    var webResourceBuilder = MvcApplication.WebResources.GetWebResourceBuilder(resource.Package, resource.FileName);
            //    if (webResourceBuilder == null)
            //    {
            //        throw new Exception($"{resource.FileName} cannot be resolved");
            //    }

            //    var webResource = webResourceBuilder.BuildResource(GetResourceOptions());
            //    version = webResource.Version;
            //    if (!webResourceBuilder.ReloadEnabled)
            //    {
            //        VersionsRepository.FreezeVersion(resource, version);
            //    }
            //}
            //var resourceContent = MvcApplication.WebResources.GetResourceContent(resource);
            //var version = resourceContent.GetVersion(this, MvcApplication.WebResources.JsonSerializer, MvcApplication.WebResources.Hasher);

            var version = MvcApplication.WebResources.ResolveVersion(this, resource);

            if (string.IsNullOrWhiteSpace(version))
            {
                return string.Empty;
            }

            return url.Action("Resource", "MetapsiResource", new { package = resource.Package, version, fileName = resource.FileName });
        }

        public ResourceBuilderOptions GetResourceOptions()
        {
            return new ResourceBuilderOptions(
                JsonSerializer,
                Metapsi.Default.ToJavaScriptOptions,
                Metapsi.Default.ToCssOptions);
        }
    }
}
