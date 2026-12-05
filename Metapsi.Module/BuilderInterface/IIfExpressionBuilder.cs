using System;

namespace Metapsi.Syntax
{
    public interface IIfExpressionBuilder<TSyntaxBuilder>
        where TSyntaxBuilder : IIfExpressionBuilder<TSyntaxBuilder>
    {
        Var<TResult> If<TResult>(
            Var<bool> check,
            Func<TSyntaxBuilder, Var<TResult>> ifTrue,
            Func<TSyntaxBuilder, Var<TResult>> ifFalse);
    }
}