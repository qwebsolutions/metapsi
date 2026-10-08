using System.Collections.Generic;

namespace Metapsi.Html;

public class CssFile : IResource, IResourceDefaultPath
{
    public CssFile(string name)
    {
        this.Name = name;
    }

    public string Name { get; }
    public HashSet<System.Action<CssBuilder>> Fragments { get; set; } = new();

    public string ResourceId => this.Name;

    public string GetDefaultPath()
    {
        var hash = Metapsi.EmbeddedFiles.Hash(this.ToCss());

        return $"/metapsi-css-file/{this.Name}?h={hash}";
    }

    public string ToCss(ToCssOptions toCssOptions = null)
    {
        CssBuilder cssBuilder = new CssBuilder();
        foreach (var fragmentBuilder in Fragments)
        {
            fragmentBuilder(cssBuilder);
        }

        return cssBuilder.Rule.ToCss(toCssOptions);
    }
}
