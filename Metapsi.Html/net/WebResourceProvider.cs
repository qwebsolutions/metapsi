namespace Metapsi.Html;

public partial class ResourceRepository
{
    public static readonly ResourceRepository Default = new ResourceRepository(Metapsi.Default.JsonSerializer, Metapsi.Default.Hasher);
}