using System.Collections.Generic;

namespace Metapsi.Html;

public static class SelfClosing
{
    public static HashSet<string> Tags = new HashSet<string>()
    {
        "area",
        "base",
        "br",
        "col",
        "embed",
        "hr",
        "img",
        "input",
        "link",
        "meta",
        "param",
        "source",
        "track",
        "wbr",
    };
}
