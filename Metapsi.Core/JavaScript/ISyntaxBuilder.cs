using System.Collections.Generic;
using Metapsi.Syntax;

namespace Metapsi;

public interface ISyntaxBuilder : ICanResolveResourcePath
{
    ModuleBuilder ModuleBuilder { get; }
    void AddSyntaxNode(SyntaxNode syntaxNode);
    List<SyntaxNode> GetNodes();
}
