namespace Metapsi.Syntax
{
    /// <summary>
    /// The read-only operations
    /// </summary>
    /// <typeparam name="TSyntaxBuilder"></typeparam>
    public interface ITransformationsBuilder<TSyntaxBuilder> :
        IConstBuilder,
        IListBuilder,
        IIfExpressionBuilder<TSyntaxBuilder>,
        ILambdaExpressionBuilder,
        INullCheckBuilder
        where TSyntaxBuilder : ITransformationsBuilder<TSyntaxBuilder>
    {
    }
}

