using System;

namespace Metapsi;

public interface IIfStatementBuilder<TSyntaxBuilder>
    where TSyntaxBuilder : ISyntaxBuilder
{
    void If(Var<bool> check, Action<TSyntaxBuilder> ifTrue, Action<TSyntaxBuilder> ifFalse);
    void If(Var<bool> check, Action<TSyntaxBuilder> ifTrue);
}
