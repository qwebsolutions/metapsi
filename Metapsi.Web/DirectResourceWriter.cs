using System.Threading.Tasks;

namespace Metapsi.Web;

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
        var resourceContent = resourceRepository.GetResourceContent(resourcePathResolver, options, resourceIdentifier);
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

