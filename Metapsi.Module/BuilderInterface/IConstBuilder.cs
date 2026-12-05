namespace Metapsi.Syntax
{
    public interface IConstBuilder
    {
        Var<T> Const<T>(T value);
    }
}

