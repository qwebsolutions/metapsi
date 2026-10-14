using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Metapsi.Html;

public class CssFragmentDependency : IDependency, IDependencyDefaultImport
{
    public string DependencyId { get; }// => QualifiedName(builder);
    Action<CssBuilder> builder;

    public CssFragmentDependency(Action<CssBuilder> build, string contentHash)
    {
        this.DependencyId = contentHash;
        this.builder = build;
    }

    public void Import(HtmlBuilder b)
    {
        CssTrackerNode cssTracker = CssTrackerNode.Get(b);
        if (cssTracker.InlineStylesheetBuilders.Contains(this.builder))
            return;
        cssTracker.InlineStylesheetBuilders.Add(this.builder);
    }
}
