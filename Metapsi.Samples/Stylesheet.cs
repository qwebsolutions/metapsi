using Metapsi.Html;

namespace Metapsi.Samples;

public class Stylesheet
{
    public static void DefaultText(CssBuilder b)
    {
        b.AddRule("body", b =>
        {
            b.AddStyle("max-width", "40rem");
            b.AddStyle("margin", "0 auto");
            b.AddStyle("padding", "3rem 1.5rem");
            b.AddStyle("display", "flex");
            b.AddStyle("flex-direction", "column");
            b.AddStyle("gap", "1.25rem");
            b.AddStyle("font-family", "system-ui, -apple-system, \"Segoe UI\", Roboto, sans-serif");
            b.AddStyle("font-size", "16px");
            b.AddStyle("line-height", "1.6");
            b.AddStyle("color", "#1f2328");
            b.AddStyle("background-color", "#f4f8f5");
        });
    }

    public static string Panel(CssBuilder b)
    {
        var className = "metapsi-sample-panel";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("padding", "1.25rem 1.5rem");
            b.AddStyle("background-color", "#ffffff");
            b.AddStyle("border", "1px solid #dbe7df");
            b.AddStyle("border-radius", "10px");
            b.AddStyle("box-shadow", "0 1px 2px rgba(16, 24, 40, 0.06)");
        });
        return className;
    }

    public static string Explainer(CssBuilder b)
    {
        var className = "metapsi-sample-explainer";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("font-size", "1.0625rem");
            b.AddStyle("color", "#424a53");
        });
        return className;
    }

    public static string Link(CssBuilder b)
    {
        var className = "metapsi-sample-link";

        b.AddRule($"a.{className}", b =>
        {
            b.AddStyle("align-self", "flex-start");
            b.AddStyle("padding", "0.625rem 1.125rem");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("background-color", "#1f7a4d");
            b.AddStyle("color", "#ffffff");
            b.AddStyle("font-weight", "600");
            b.AddStyle("text-decoration", "none");
        });

        b.AddRule($"a.{className}:hover", b =>
        {
            b.AddStyle("background-color", "#17603c");
            b.AddStyle("cursor", "pointer");
        });
        return className;
    }

    public static string FormRow(CssBuilder b)
    {
        var className = "metapsi-sample-form-row";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("display", "flex");
            b.AddStyle("gap", "0.5rem");
        });
        return className;
    }

    public static string Input(CssBuilder b)
    {
        var className = "metapsi-sample-input";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("flex", "1");
            b.AddStyle("min-width", "0");
            b.AddStyle("padding", "0.625rem 0.75rem");
            b.AddStyle("font", "inherit");
            b.AddStyle("color", "inherit");
            b.AddStyle("border", "1px solid #d0d7de");
            b.AddStyle("border-radius", "8px");
        });

        b.AddRule($".{className}:focus", b =>
        {
            b.AddStyle("outline", "2px solid #1f7a4d");
            b.AddStyle("outline-offset", "0");
            b.AddStyle("border-color", "transparent");
        });
        return className;
    }

    public static string Button(CssBuilder b)
    {
        var className = "metapsi-sample-button";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("padding", "0.625rem 1.125rem");
            b.AddStyle("font", "inherit");
            b.AddStyle("font-weight", "600");
            b.AddStyle("color", "#ffffff");
            b.AddStyle("background-color", "#1f7a4d");
            b.AddStyle("border", "none");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("cursor", "pointer");
        });

        b.AddRule($".{className}:hover:not(:disabled)", b =>
        {
            b.AddStyle("background-color", "#17603c");
        });

        b.AddRule($".{className}:disabled", b =>
        {
            b.AddStyle("opacity", "0.45");
            b.AddStyle("cursor", "not-allowed");
        });
        return className;
    }
}
