using System.Collections.Generic;

namespace Metapsi.Syntax
{
    public interface IListBuilder<TSyntaxBuilder>
        where TSyntaxBuilder : IListBuilder<TSyntaxBuilder>
    {
        Var<List<T>> List<T>(IEnumerable<Var<T>> items);
    }
}