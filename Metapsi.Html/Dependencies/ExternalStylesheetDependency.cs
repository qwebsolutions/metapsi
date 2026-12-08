using System;

namespace Metapsi.Html;

public class EmbeddedStylesheetDependency : IDependency, IInlineImport
{
    private readonly EmbeddedResource embeddedResource;

    public EmbeddedStylesheetDependency(EmbeddedResource embeddedResource)
    {
        this.embeddedResource = embeddedResource;
    }

    public string DependencyId => embeddedResource.FileName;

    Action<HtmlBuilder> IInlineImport.Import()
    {
        return b =>
        {
            var path = b.ResolvePath(this.embeddedResource);
            b.HeadAppend(
                b.HtmlLink(
                    b =>
                    {
                        b.SetRel("stylesheet");
                        b.SetHref(path);
                    }));
        };
    }
}