using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi.Html;

public class ServerVar<T> : Var<T>
{
    public ServerVar(T value)
    {
        this.ServerSideValue = value;
    }
    public T ServerSideValue { get; private set; }

    public override Var<TOther> As<TOther>()
    {
        if (ServerSideValue is TOther other)
        {
            return new ServerVar<TOther>(other);
        }
        else
        {
            throw new InvalidOperationException($"Server variable does not support cast to {typeof(TOther).Name}");
        }
    }
}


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