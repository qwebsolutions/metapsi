using Metapsi.Html;
using System;
using System.Web.Mvc;

namespace Metapsi.Scenario.MVC
{
    public class MvcResourceResolver : Metapsi.IResourceResolver
    {
        private readonly UrlHelper url;

        public MvcResourceResolver(UrlHelper url)
        {
            this.url = url;
        }

        public bool TryResolveDependencyResource(string dependencyId, out Metapsi.IResource resource)
        {
            return WebResourceProvider.Default.TryGetByDependencyId(dependencyId, out resource);
        }

        public string ResolvePath(Metapsi.IResource resource)
        {
            if (!GlobalServices.VersionsRepository.TryGetVersion(resource.Package, resource.FileName, out var version))
            {
                var webResourceBuilder = WebResourceProvider.Default.GetWebResourceBuilder(resource.Package, resource.FileName);
                if (webResourceBuilder == null)
                {
                    throw new Exception($"{resource.FileName} cannot be resolved");
                }

                var webResource = webResourceBuilder.BuildResource(GetResourceOptions());
                version = webResource.Version;
                if (!webResourceBuilder.ReloadEnabled)
                {
                    GlobalServices.VersionsRepository.FreezeVersion(resource, version);
                }
            }

            return url.Action("Resource", "Samples", new { package = resource.Package, version = version, fileName = resource.FileName });
        }

        public WebResourceProvider.ResourceOptions GetResourceOptions()
        {
            return new WebResourceProvider.ResourceOptions(
                this,
                GlobalServices.JsonSerializer,
                Metapsi.Default.ToJavaScriptOptions,
                Metapsi.Default.ToCssOptions);
        }
    }
}
