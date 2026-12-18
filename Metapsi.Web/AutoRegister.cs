using Metapsi.Html;

namespace Metapsi.Web;

public class AutoRegister : IAutoRegisterPackage
{
    public void Register(ResourceRepository webResourceProvider)
    {
        All(webResourceProvider);
    }

    public static void All(ResourceRepository webResourceProvider)
    {
        var assembly = typeof(AutoRegister).Assembly;
        foreach (var rn in assembly.GetManifestResourceNames())
        {
            webResourceProvider.Register(null, EmbeddedResource.Hashed(assembly, rn, webResourceProvider.Hasher), false);
        }
    }
}