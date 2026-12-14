using Metapsi.Syntax;

namespace Metapsi.Html;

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
            webResourceProvider.Register(EmbeddedResource.Hashed(assembly, rn, webResourceProvider.Hasher));
        }

        webResourceProvider.Register(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.MetapsiCoreJs.FileName, webResourceProvider.Hasher));
        webResourceProvider.Register(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.LinqJsResource.FileName, webResourceProvider.Hasher));
        webResourceProvider.Register(EmbeddedResource.Hashed(typeof(Core).Assembly, Metapsi.Syntax.Core.UuidJs.FileName, webResourceProvider.Hasher));
    }
}
