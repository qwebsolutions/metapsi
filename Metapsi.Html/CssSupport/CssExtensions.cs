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

    /// <summary>
    /// Requires a CSS fragment
    /// </summary>
    /// <param name="b"></param>
    /// <param name="build"></param>
    public static void RequireCss(this ICanRequireDependency b, Action<CssBuilder> build)
    {
        CssBuilder cssBuilder = new CssBuilder();
        build(cssBuilder);
        var outRule = cssBuilder.Rule.ToCss(new ToCssOptions());
        var hash = EmbeddedFiles.Hash(outRule);
        b.Require(new CssFragmentDependency(build, hash));
    }

    /// <summary>
    /// Requires a CSS fragment and returns multiple class names
    /// </summary>
    /// <param name="b"></param>
    /// <param name="build"></param>
    /// <returns>Class names to use, in case there are more</returns>
    public static TClassNames RequireCss<TClassNames>(this ICanRequireDependency b, Func<CssBuilder, TClassNames> build)
    {
        CssBuilder cssBuilder = new CssBuilder();
        var className = build(cssBuilder);
        var outRule = cssBuilder.Rule.ToCss(new ToCssOptions());
        var hash = EmbeddedFiles.Hash(outRule);

        b.Require(new CssFragmentDependency(b => build(b), hash));
        return className;
    }

    /// <summary>
    /// Requires a CSS fragment and returns a class name
    /// </summary>
    /// <param name="b"></param>
    /// <param name="build"></param>
    /// <returns>Class name to use, in case it is a single one</returns>
    public static string RequireCss(this ICanRequireDependency b, Func<CssBuilder, string> build)
    {
        return RequireCss<string>(b, build);
    }
}