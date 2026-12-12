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
            await MvcResourceResolver.ResourceWriter.WriteAsync(
                package,
                version,
                fileName,
                new CfHttpResponse(System.Web.HttpContext.Current.Response),
                new MvcResourceResolver(Url).GetResourceOptions());
        }
    }

    public class MvcResourceResolver : Metapsi.IResourceResolver
    {
        private static readonly Metapsi.IJsonSerializer JsonSerializer = new NewtonsoftJsonSerializer();
        private static readonly VersionsRepository VersionsRepository = new VersionsRepository();
        internal static readonly IResourceWriter ResourceWriter = new InMemoryResourceWriter(MvcApplication.webResources);

        private readonly UrlHelper url;

        public IResourceRepository Repository => MvcApplication.webResources;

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
            if (!VersionsRepository.TryGetVersion(resource.Package, resource.FileName, out var version))
            {
                var webResourceBuilder = MvcApplication.webResources.GetWebResourceBuilder(resource.Package, resource.FileName);
                if (webResourceBuilder == null)
                {
                    throw new Exception($"{resource.FileName} cannot be resolved");
                }

                var webResource = webResourceBuilder.BuildResource(GetResourceOptions());
                version = webResource.Version;
                if (!webResourceBuilder.ReloadEnabled)
                {
                    VersionsRepository.FreezeVersion(resource, version);
                }
            }

            return url.Action("Resource", "MetapsiResource", new { package = resource.Package, version = version, fileName = resource.FileName });
        }

        public WebResourceProvider.ResourceOptions GetResourceOptions()
        {
            return new WebResourceProvider.ResourceOptions(
                this,
                JsonSerializer,
                Metapsi.Default.ToJavaScriptOptions,
                Metapsi.Default.ToCssOptions);
        }
    }
}
