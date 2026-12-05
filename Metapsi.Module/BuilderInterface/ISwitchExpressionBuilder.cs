using System;

namespace Metapsi.Syntax
{
    public interface ISwitchExpressionBuilder<TSyntaxBuilder> : IIfExpressionBuilder<TSyntaxBuilder>
        where TSyntaxBuilder : ISwitchExpressionBuilder<TSyntaxBuilder>
    {
        Var<TResult> Switch<TResult, TInput>(
            Var<TInput> v,
            Func<TSyntaxBuilder, Var<TResult>> @default,
            params (TInput, Func<TSyntaxBuilder, Var<TResult>>)[] cases);
    }
}