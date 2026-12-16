using Metapsi.Html;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public class Stylesheet
{
    public static CssFragment DefaultText()
    {
        return new CssFragment(
            nameof(DefaultText),
            b =>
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
                    b.AddStyle("background-color", "#f5f6f8");
                });
            });
    }

    public static string Panel(StylesheetBuilder b)
    {
        var className = "metapsi-sample-panel";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("padding", "1.25rem 1.5rem");
            b.AddStyle("background-color", "#ffffff");
            b.AddStyle("border", "1px solid #dde1e7");
            b.AddStyle("border-radius", "10px");
            b.AddStyle("box-shadow", "0 1px 2px rgba(16, 24, 40, 0.06)");
        });
        return className;
    }

    public static string Explainer(StylesheetBuilder b)
    {
        var className = "metapsi-sample-explainer";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("font-size", "0.875rem");
            b.AddStyle("color", "#6a737d");
        });
        return className;
    }

    public static string SkeletonClass(StylesheetBuilder b)
    {
        const string className = "skeleton";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("color", "transparent");
            b.AddStyle("border-radius", "0.25em");
            b.AddStyle("background", "linear-gradient(90deg, rgba(0,0,0,.08) 25%, rgba(0,0,0,.16) 37%, rgba(0,0,0,.08) 63%)");
            b.AddStyle("background-size", "400% 100%");
            b.AddStyle("animation", "skeleton-shimmer 1.4s ease infinite");
            b.AddStyle("user-select", "none");
        });

        b.AddGroup("@keyframes skeleton-shimmer", b =>
        {
            b.AddRule("from", b => b.AddStyle("background-position", "100% 50%"));
            b.AddRule("to", b => b.AddStyle("background-position", "0 50%"));
        });

        b.AddGroup("@media (prefers-reduced-motion: reduce)", b =>
        {
            b.AddRule($".{className}", b => b.AddStyle("animation", "none"));
        });

        return className;
    }

    public static string PageNote(StylesheetBuilder b)
    {
        var className = "metapsi-sample-page-note";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("padding", "0.25rem 0 0.25rem 0.875rem");
            b.AddStyle("border-left", "3px solid #dde1e7");
        });
        return className;
    }

    public static string Link(StylesheetBuilder b)
    {
        var className = "metapsi-sample-link";

        b.AddRule($"a.{className}", b =>
        {
            b.AddStyle("align-self", "flex-start");
            b.AddStyle("padding", "0.625rem 1.125rem");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("background-color", "#475569");
            b.AddStyle("color", "#ffffff");
            b.AddStyle("font-weight", "600");
            b.AddStyle("text-decoration", "none");
        });

        b.AddRule($"a.{className}:hover", b =>
        {
            b.AddStyle("background-color", "#334155");
            b.AddStyle("cursor", "pointer");
        });
        return className;
    }

    public static string MessageBoard(StylesheetBuilder b)
    {
        var className = "metapsi-sample-message-board";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("display", "flex");
            b.AddStyle("flex-direction", "column");
            b.AddStyle("gap", "0.75rem");
        });
        return className;
    }


    public static string Messages(StylesheetBuilder b)
    {
        var className = "metapsi-sample-messages";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("list-style", "none");
            b.AddStyle("margin", "0");
            b.AddStyle("padding", "0");
            b.AddStyle("display", "flex");
            b.AddStyle("flex-direction", "column");
            b.AddStyle("gap", "0.5rem");
        });

        b.AddRule($".{className} li", b =>
        {
            b.AddStyle("display", "flex");
            b.AddStyle("flex-direction", "column");
            b.AddStyle("padding", "0.5rem 0.75rem");
            b.AddStyle("background-color", "#f5f6f8");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("white-space", "pre-wrap");
            b.AddStyle("overflow-wrap", "anywhere");
        });
        return className;
    }

    public static string EmptyState(StylesheetBuilder b)
    {
        var className = "metapsi-sample-empty-state";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("padding", "1rem");
            b.AddStyle("border", "1px dashed #d0d7de");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("text-align", "center");
            b.AddStyle("color", "#6a737d");
        });
        return className;
    }

    public static string MessageTime(StylesheetBuilder b)
    {
        var className = "metapsi-sample-message-time";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("font-size", "0.8125rem");
            b.AddStyle("color", "#6a737d");
        });
        return className;
    }

    public static string Input(StylesheetBuilder b)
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
            b.AddStyle("resize", "vertical");
        });

        b.AddRule($".{className}:focus", b =>
        {
            b.AddStyle("outline", "2px solid #475569");
            b.AddStyle("outline-offset", "0");
            b.AddStyle("border-color", "transparent");
        });
        return className;
    }

    public static string Button(StylesheetBuilder b)
    {
        var className = "metapsi-sample-button";

        b.AddRule($".{className}", b =>
        {
            b.AddStyle("align-self", "flex-start");
            b.AddStyle("padding", "0.625rem 1.125rem");
            b.AddStyle("font", "inherit");
            b.AddStyle("font-weight", "600");
            b.AddStyle("color", "#ffffff");
            b.AddStyle("background-color", "#475569");
            b.AddStyle("border", "none");
            b.AddStyle("border-radius", "8px");
            b.AddStyle("cursor", "pointer");
        });

        b.AddRule($".{className}:hover:not(:disabled)", b =>
        {
            b.AddStyle("background-color", "#334155");
        });

        b.AddRule($".{className}:disabled", b =>
        {
            b.AddStyle("opacity", "0.45");
            b.AddStyle("cursor", "not-allowed");
        });
        return className;
    }
}
