namespace Metapsi;

public class ResourceBuilderOptions
{
    public ResourceBuilderOptions(IJsonSerializer jsonSerializer, ToJavaScriptOptions toJavaScriptOptions, ToCssOptions toCssOptions)
    {
        JsonSerializer = jsonSerializer;
        ToJavaScriptOptions = toJavaScriptOptions;
        ToCssOptions = toCssOptions;
    }

    public IJsonSerializer JsonSerializer { get; }
    public IResourcePathResolver ResourceResolver { get; }

    public ToJavaScriptOptions ToJavaScriptOptions { get; }
    public ToCssOptions ToCssOptions { get; }
}
