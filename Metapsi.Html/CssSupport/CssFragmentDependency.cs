using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public class CssFragmentDependency : IDependency, IDependencyDefaultImport
{
    public string DependencyId => QualifiedName(builder.Method);
    Action<CssBuilder> builder;

    public CssFragmentDependency(Action<CssBuilder> build)
    {
        this.builder = build;
    }

    public void Import(HtmlBuilder b)
    {
        CssTrackerNode cssTracker = CssTrackerNode.Get(b);
        if (cssTracker.InlineStylesheetBuilders.Contains(this.builder))
            return;
        cssTracker.InlineStylesheetBuilders.Add(this.builder);
    }

    internal static string QualifiedName(System.Reflection.MethodInfo methodInfo)
    {
        // Allow nested types, useful for ParentClass.Defs type of pattern
        List<string> parentTypes = new List<string>();
        Type parentType = methodInfo.DeclaringType;
        parentTypes.Add(parentType.Name);
        while (true)
        {
            parentType = parentType.DeclaringType;
            if (parentType == null)
                break;
            parentTypes.Add(parentType.Name);
        }
        var parentSegment = string.Join("_", parentTypes.ToArray().Reverse());

        // Add parameters count because C# supports method overloading
        return $"{parentSegment}_{methodInfo.Name}_{methodInfo.GetParameters().Count() - 1}";// All start with SyntaxBuilder, skip that
    }
}
