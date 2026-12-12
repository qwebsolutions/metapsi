using Metapsi.Html;

namespace Metapsi.Web;

public class AutoRegister : IAutoRegisterPackage
{
    public void Register(WebResourceProvider webResourceProvider)
    {
        All(webResourceProvider);
    }

    public static void All(WebResourceProvider webResourceProvider)
    {
        var assembly = typeof(AutoRegister).Assembly;
        foreach (var rn in assembly.GetManifestResourceNames())
        {
            webResourceProvider.RegisterEmbeddedResource(EmbeddedResource.Hashed(assembly, rn, webResourceProvider.Hasher));
        }
    }
}