using System.Collections.Generic;

namespace Metapsi;

public interface IListBuilder
{
    Var<List<T>> List<T>(IEnumerable<Var<T>> items);
}