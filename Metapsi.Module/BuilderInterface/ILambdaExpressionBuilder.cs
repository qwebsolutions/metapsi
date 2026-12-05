using System;
using System.Linq.Expressions;

namespace Metapsi.Syntax
{
    public interface ILambdaExpressionBuilder<TSyntaxBuilder>
        where TSyntaxBuilder : ILambdaExpressionBuilder<TSyntaxBuilder>
    {
        Var<TResult> Get<TInput, TResult>(
            Var<TInput> input,
            Expression<Func<TInput, TResult>> expression);

        Var<TResult> Get<TInput1, TInput2, TResult>(
            Var<TInput1> input1,
            Var<TInput2> input2,
            Expression<Func<TInput1, TInput2, TResult>> expression);

        Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(
            Var<TInput1> input1,
            Var<TInput2> input2,
            Var<TInput3> input3,
            Expression<Func<TInput1, TInput2, TInput3, TResult>> expression);

        Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(
            Var<TInput1> input1,
            Var<TInput2> input2,
            Var<TInput3> input3,
            Var<TInput4> input4,
            Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression);

        Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(
            Var<TInput1> input1,
            Var<TInput2> input2,
            Var<TInput3> input3,
            Var<TInput4> input4,
            Var<TInput5> input5,
            Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression);

        Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(
            Var<TInput1> input1,
            Var<TInput2> input2,
            Var<TInput3> input3,
            Var<TInput4> input4,
            Var<TInput5> input5,
            Var<TInput6> input6,
            Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression);
    }
}
