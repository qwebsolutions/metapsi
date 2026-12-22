using Metapsi.Html;
using Metapsi.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Metapsi
{
    internal class ResourcePathResolver : IResourcePathResolver
    {
        internal const string ResourceEndpointName = "metapsi-resource";

        private readonly HttpContext httpContext;
        private readonly ResourceRepository webResourceProvider;

        internal ResourcePathResolver(
            HttpContext httpContext,
            ResourceRepository webResourceProvider)
        {
            this.httpContext = httpContext;
            this.webResourceProvider = webResourceProvider;
        }

        //public bool TryResolveDependencyResource(string dependencyId, out IResourceContent resource)
        //{
        //    if (this.webResourceProvider.TryGetByDependencyId(dependencyId, out IResourceContent local))
        //    {
        //        resource = local;
        //        return true;
        //    }

        //    resource = null;
        //    return false;
        //}

        public string ResolvePath(ResourceIdentifier resource)
        {
            //if (!this.versionsRepository.TryGetVersion(resource.Package, resource.FileName, out var version))
            //{
            //    var webResourceBuilder = webResourceProvider.GetWebResourceBuilder(resource.Package, resource.FileName);
            //    if (webResourceBuilder == null)
            //    {
            //        throw new Exception($"{resource.FileName} cannot be resolved");
            //    }
            //    var resourceOptions = httpContext.GetResourceOptions();
            //    var webResource = webResourceBuilder.BuildResource(resourceOptions);
            //    version = webResource.Version;
            //    if (!webResourceBuilder.ReloadEnabled)
            //    {
            //        this.versionsRepository.FreezeVersion(resource, webResource.Version);
            //    }
            //}

            //var content = this.webResourceProvider.GetResourceContent(resource);
            //var version = content.GetVersion(this, webResourceProvider.JsonSerializer, webResourceProvider.Hasher);

            //var version = this.webResourceProvider.ResolveVersion(this, resource);
            var version = resource.Version;
            if (version == ResourceIdentifier.DynamicVersion)
            {
                var content = this.webResourceProvider.GetResourceContent(this, new ResourceBuilderOptions(Default.JsonSerializer, Default.ToJavaScriptOptions, Default.ToCssOptions), resource);
                if (content == null)
                {
                    return string.Empty;
                }
                version = content.ResourceIdentifier.Version;
            }

            var linkGenerator = httpContext.RequestServices.GetRequiredService<LinkGenerator>();
            var path = linkGenerator.GetPathByName(
                ResourceEndpointName,
                new
                {
                    package = resource.Package,
                    version,
                    fileName = resource.FileName
                });

            return path;
        }
    }
}