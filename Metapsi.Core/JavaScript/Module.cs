using System.Collections.Generic;

namespace Metapsi.Syntax;

/// <summary>
/// The abstract syntax tree of the module
/// </summary>
public class Module
{
    /// <summary>
    /// Key = source
    /// </summary>
    public Dictionary<string, Syntax.Import> Imports { get; set; } = new Dictionary<string, Syntax.Import>();
    public List<Syntax.SyntaxNode> Nodes { get; set; } = new List<Syntax.SyntaxNode>(); // AssignmentNode or CallNode
}
