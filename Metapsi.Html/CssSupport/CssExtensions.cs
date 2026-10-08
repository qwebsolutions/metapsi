using System;

namespace Metapsi.Html;

public static class CssExtensions
{
    public static IHtmlNode CssFileReference(this HtmlBuilder b, CssFile cssFile)
    {
        var tracker = CssTrackerNode.Get(b);
        if (tracker != null)
        {
            foreach (var fragment in cssFile.Fragments)
            {
                tracker.ExternalStylesheetBuilders.Add(fragment);
            }
        }

        var path = b.ResolvePath(cssFile);
        return b.HtmlLink(
            b =>
            {
                b.SetRel("stylesheet");
                b.SetHref(path);
            });
    }

    public static void RequireCss(this ICanRequireDependency b, Action<CssBuilder> build)
    {
        b.Require(new CssFragmentDependency(build));
    }
}