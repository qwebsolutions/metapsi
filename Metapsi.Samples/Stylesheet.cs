using Metapsi.Html;

namespace Metapsi.Samples;

public class Stylesheet
{
    public static void DefaultText(CssBuilder b)
    {
        b.AddRule("body", b =>
        {
            b.AddStyle("font-family", "sans-serif");
            b.AddStyle("color", "#333");
        });
    }

    public static string Link(CssBuilder b)
    {
        var className = "metapsi-sample-link";

        b.AddRule($"a.{className}:hover", b =>
        {
            b.AddStyle("text-decoration", "underline");
            b.AddStyle("cursor", "pointer");
        });
        return className;
    }
}
