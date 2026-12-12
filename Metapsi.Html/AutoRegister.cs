using Metapsi.Syntax;

namespace Metapsi.Html;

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

        webResourceProvider.RegisterEmbeddedResource(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.MetapsiCoreJs.FileName, webResourceProvider.Hasher));
        webResourceProvider.RegisterEmbeddedResource(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.LinqJsResource.FileName, webResourceProvider.Hasher));
        webResourceProvider.RegisterEmbeddedResource(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.UuidJs.FileName, webResourceProvider.Hasher));
    }
}
