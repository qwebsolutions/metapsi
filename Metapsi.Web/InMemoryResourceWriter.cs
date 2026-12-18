using Metapsi.Html;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;

namespace Metapsi.Web;

//public class InMemoryResourceWriter : IResourceWriter
//{
//    private ConcurrentDictionary<string, WebResource> webResources = new ConcurrentDictionary<string, WebResource>();

//    private readonly WebResourceProvider webResourceProvider;

//    public InMemoryResourceWriter(WebResourceProvider webResourceProvider)
//    {
//        this.webResourceProvider = webResourceProvider;
//    }

//    public async Task WriteAsync(string package, string version, string fileName, CfHttpResponse response, WebResourceProvider.ResourceOptions resourceOptions)
//    {
//        var key = $"{package}/{version}/{fileName}";
//        if (!webResources.TryGetValue(key, out var webResource))
//        {
//            var webResourceBuilder = webResourceProvider.GetWebResourceBuilder(package, fileName);
//            if (webResourceBuilder == null)
//            {
//                await response.SetStatusCode(404);
//                return;
//            }

//            webResource = webResourceBuilder.BuildResource(resourceOptions);
//            if (webResource.Version != version)
//            {
//                await response.SetStatusCode(404);
//                return;
//            }
//            webResources[key] = webResource;
//        }

//        response.SetContentTypeHeader(HttpExtensions.GetMimeTypeForFileExtension(fileName));
//        response.SetCacheControlHeader("public,max-age=31536000");
//        await webResource.WriteAsync(response.BodyStream());
//    }
//}

public class DirectResourceWriter : IResourceWriter
{
    private readonly ResourceRepository resourceRepository;

    public DirectResourceWriter(ResourceRepository resourceRepository)
    {
        this.resourceRepository = resourceRepository;
    }

    public async Task WriteAsync(CfHttpResponse intoResponse, IResourcePathResolver resourcePathResolver, ResourceIdentifier resourceIdentifier, ResourceBuilderOptions options)
    {
        if(resourceIdentifier.Version == ResourceIdentifier.DynamicVersion)
        {
            throw new System.ArgumentOutOfRangeException($"Resource identifier {resourceIdentifier.Package}/{resourceIdentifier.FileName} does not have a valid version: {resourceIdentifier.Version}");
        }
        var resourceContent = resourceRepository.GetResourceContent(resourcePathResolver, resourceIdentifier);
        if(resourceContent == null)
        {
            await intoResponse.SetStatusCode(404);
            return;
        }
        else
        {
            intoResponse.SetContentTypeHeader(HttpExtensions.GetMimeTypeForFileExtension(resourceIdentifier.FileName));
            intoResponse.SetCacheControlHeader("public,max-age=31536000");
            await resourceContent.WriteAsync(intoResponse.BodyStream());
        }
    }
}

