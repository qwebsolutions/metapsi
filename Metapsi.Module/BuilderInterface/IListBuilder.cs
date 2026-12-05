using System.Collections.Generic;

namespace Metapsi.Syntax
{
    public interface IListBuilder
    {
        Var<List<T>> List<T>(IEnumerable<Var<T>> items);
    }
}