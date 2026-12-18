using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Metapsi.Syntax
{
    public interface IForeachBuilder<TSyntaxBuilder> where TSyntaxBuilder : IForeachBuilder<TSyntaxBuilder>
    {
        void Foreach<TItem>(
            Var<List<TItem>> collection,
            Action<TSyntaxBuilder, Var<TItem>, Var<int>> onItem);

        void Foreach<TItem>(
            Var<List<TItem>> collection,
            Action<TSyntaxBuilder, Var<TItem>> onItem);
    }
}
