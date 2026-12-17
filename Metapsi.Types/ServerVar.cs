using Metapsi.Syntax;
using System;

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
