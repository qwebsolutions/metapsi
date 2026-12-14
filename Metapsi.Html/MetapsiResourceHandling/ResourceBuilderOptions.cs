namespace Metapsi;

public class ResourceBuilderOptions
{
    public ResourceBuilderOptions(IJsonSerializer jsonSerializer, IResourcePathResolver resourceResolver, ToJavaScriptOptions toJavaScriptOptions, ToCssOptions toCssOptions)
    {
        JsonSerializer = jsonSerializer;
        ResourceResolver = resourceResolver;
        ToJavaScriptOptions = toJavaScriptOptions;
        ToCssOptions = toCssOptions;
    }

    public IJsonSerializer JsonSerializer { get; }
    public IResourcePathResolver ResourceResolver { get; }

    public ToJavaScriptOptions ToJavaScriptOptions { get; }
    public ToCssOptions ToCssOptions { get; }
}
