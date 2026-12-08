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
            webResourceProvider.RegisterEmbeddedResource(EmbeddedResource.Hashed(assembly, rn));
        }

        webResourceProvider.RegisterEmbeddedResource(Metapsi.Syntax.Core.MetapsiCoreJs);
        webResourceProvider.RegisterEmbeddedResource(Metapsi.Syntax.Core.LinqJsResource);
        webResourceProvider.RegisterEmbeddedResource(Metapsi.Syntax.Core.UuidJs);
    }
}
