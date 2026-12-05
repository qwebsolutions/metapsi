namespace Metapsi.Syntax
{
    public interface IConstBuilder<TSyntaxBuilder>
        where TSyntaxBuilder : IConstBuilder<TSyntaxBuilder>
    {
        Var<T> Const<T>(T value);
    }
}