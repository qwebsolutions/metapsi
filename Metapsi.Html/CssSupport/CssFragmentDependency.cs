using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Metapsi.Html;

public class CssFragmentDependency : IDependency, IDependencyDefaultImport
{
    public string DependencyId { get; }// => QualifiedName(builder);
    public Action<CssBuilder> Builder { get; }

    public CssFragmentDependency(Action<CssBuilder> build)
    {
        this.Builder = build;
        CssBuilder cssBuilder = new CssBuilder();
        build(cssBuilder);
        var outRule = cssBuilder.Rule.ToCss(new ToCssOptions());
        var hash = EmbeddedFiles.Hash(outRule);
        this.DependencyId = hash;
    }

    public CssFragmentDependency(Action<CssBuilder> build, string contentHash)
    {
        this.DependencyId = contentHash;
        this.Builder = build;
    }

    public void Import(HtmlBuilder b)
    {
        CssTrackerNode cssTracker = CssTrackerNode.Get(b);
        if (cssTracker.InPageFragments.Any(x => x.DependencyId == this.DependencyId))
            return;
        cssTracker.InPageFragments.Add(this);
    }
}
