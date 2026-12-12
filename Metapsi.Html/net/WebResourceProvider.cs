namespace Metapsi.Html;

public partial class WebResourceProvider
{
    public static readonly WebResourceProvider Default = new WebResourceProvider(Metapsi.Default.JsonSerializer, Metapsi.Default.Hasher);
}