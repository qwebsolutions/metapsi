//using System.Text.Json;

using System.Collections.Generic;

namespace Metapsi.Html;

public interface IAutoRegisterPackage
{
    void Register(ResourceRepository webResourceProvider);
}
