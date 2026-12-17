namespace Metapsi.Syntax
{
    public interface INullCheckBuilder
    {
        Var<bool> HasValue(Var<string> v);
        Var<bool> HasObject<T>(Var<T> v);
    }
}

