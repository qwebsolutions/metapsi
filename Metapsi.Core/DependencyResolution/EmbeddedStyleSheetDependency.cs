using System;
using System.Collections.Generic;

namespace Metapsi.Html;

public class EmbeddedStyleSheetDependency : IDependency
{
    public EmbeddedStyleSheetDependency(ResourceIdentifier resourceIdentifier)
    {
        this.ResourceIdentifier = resourceIdentifier;
        this.DependencyId = $"{resourceIdentifier.Package}/{resourceIdentifier.Version}/{resourceIdentifier.FileName}";
    }

    public string DependencyId { get; }
    public ResourceIdentifier ResourceIdentifier { get; }

    public Metapsi.DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var path = b.ResolvePath(this.ResourceIdentifier);
        if (string.IsNullOrEmpty(path))
        {
            throw new Exception($"Stylesheet cannot be resolved: {this.ResourceIdentifier.FileName}");
        }

        return new Metapsi.DependencyImport(
            b.Tag(
                "link",
                b =>
                {
                    b.SetAttribute("rel", "stylesheet");
                    b.SetAttribute("href", path);
                }),
            new List<IDependency>(),
            new List<IDependency>());
    }
}
