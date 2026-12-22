using System;
using System.ComponentModel;

namespace Metapsi;

public abstract class IVariable
{
    [Obsolete]
    public void RememberToUseTheBuilder_b__VariablesAreJustEmptyPlaceholders()
    {
    }

    [Obsolete]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public override string ToString()
    {
        return base.ToString();
    }

    [Obsolete]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public override bool Equals(object obj)
    {
        return base.Equals(obj);
    }
    [Obsolete]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public override int GetHashCode()
    {
        return base.GetHashCode();
    }

    public abstract Var<T> As<T>();
}

