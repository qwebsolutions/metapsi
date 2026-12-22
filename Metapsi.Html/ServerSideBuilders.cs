using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi.Html;


public static class AttributesBuilderExtensions
{

    public static void SetClass<TTag>(this AttributesBuilder<TTag> b, string className)
    {
        b.SetAttribute("class", className);
    }

    public static void SetStyle<TTag>(this AttributesBuilder<TTag> b, string styles)
    {
        b.SetAttribute("style", styles);
    }
}