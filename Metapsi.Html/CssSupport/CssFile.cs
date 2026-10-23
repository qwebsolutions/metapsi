using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public class CssFile : IResource, IResourceDefaultPath
{
    public CssFile(string name)
    {
        this.Name = name;
    }

    public string Name { get; }
    public List<CssFragment> Fragments { get; set; } = new();

    public string ResourceId => this.Name;

    public string GetDefaultPath()
    {
        var hash = Metapsi.EmbeddedFiles.Hash(this.ToCss());

        return $"/metapsi-css-file/{this.Name}?h={hash}";
    }

    public CssFile Add(CssFragment cssFragment)
    {
        if (!Fragments.Any(x => x.DependencyId == cssFragment.DependencyId))
        {
            this.Fragments.Add(cssFragment);
        }
        return this;
    }

    public string ToCss(ToCssOptions toCssOptions = null)
    {
        CssBuilder cssBuilder = new CssBuilder();
        foreach (var cssFragment in Fragments)
        {
            cssFragment.Builder(cssBuilder);
        }

        return cssBuilder.Rule.ToCss(toCssOptions);
    }
}
