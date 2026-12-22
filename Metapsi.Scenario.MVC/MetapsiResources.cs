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

        public string ResolvePath(ResourceIdentifier resource)
        {
            string version = resource.Version;
            if (version == ResourceIdentifier.DynamicVersion)
            {
                var content = MvcApplication.WebResources.GetResourceContent(this, MvcApplication.ResourceBuilderOptions, resource);
                if (content == null)
                    return string.Empty;

                version = content.ResourceIdentifier.Version;
                //var version = MvcApplication.WebResources.ResolveVersion(this, resource);
            }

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
