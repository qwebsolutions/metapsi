using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Metapsi.Syntax;

public enum NodeType
{
    Literal, // 42, "John", { Name: "" }
    Identifier, // points to a variable
    Assignment, // var a = "John"
    Fn, // Function definition
    Linq, // Linq expression
    Call, // Function call
    Comment // Comment node
}

/// <summary>
/// 
/// </summary>
public class LocalRename : IEquatable<LocalRename>
{
    public string Import { get; set; }
    public string LocalName { get; set; }

    public override bool Equals(object obj)
    {
        if (obj == null)
            return false;

        if (!(obj is LocalRename)) return false;

        LocalRename other = (LocalRename)obj;

        return this.Import == other.Import && this.LocalName == other.LocalName;
    }

    public bool Equals(LocalRename other)
    {
        return this.Import == other.Import && this.LocalName == other.LocalName;
    }

    public override int GetHashCode()
    {
        return this.Import.GetHashCode() ^ this.LocalName.GetHashCode();
    }
}

public class Import
{
    /// <summary>
    /// Local name for default export
    /// </summary>
    public string Default { get; set; }

    /// <summary>
    /// Import with no name, performs side effect
    /// </summary>
    public bool SideEffect { get; set; }

    /// <summary>
    /// Named imports
    /// </summary>
    public HashSet<string> Imports { get; set; } = new HashSet<string>();

    /// <summary>
    /// Local renames. Could be multiple for same import
    /// </summary>
    public HashSet<LocalRename> Locals { get; set; } = new HashSet<LocalRename>();
}

public class SyntaxNode
{
    public LiteralNode Literal { get; set; }
    public IdentifierNode Identifier { get; set; }
    public AssignmentNode Assignment { get; set; }
    public FnNode Fn { get; set; }
    public LinqNode Linq { get; set; }
    public CallNode Call { get; set; }
    public CommentNode Comment { get; set; }
}

public class LiteralNode
{
    /// <summary>
    /// Keeps the actual reference. The value is only converted to JSON at module output, using the output settings
    /// </summary>
    public object Value { get; set; }
}

public class IdentifierNode
{
    //public NodeType Type => NodeType.Identifier;
    public string Name { get; set; }
}

public class AssignmentNode
{
    public string DebugType { get; set; }
    public string Name { get; set; }
    public SyntaxNode Node { get; set; }
}

public class FnNode
{
    public string DebugSource { get; set; }

    public List<string> Parameters { get; set; } = new List<string>();
    public List<SyntaxNode> Body { get; set; } = new List<SyntaxNode>(); // Assignment nodes
    public string Return { get; set; } // Optional, return identifier name
}

public class LinqNode
{
    //public NodeType Type => NodeType.Linq;
    public string Expr { get; set; } // Expression is a string so it can be called in environments where the initial C# types are not defined
}

public class CallNode
{
    /// <summary>
    /// IdentifierNode or FnNode
    /// </summary>
    public SyntaxNode Fn { get; set; }
    public List<SyntaxNode> Arguments { get; set; } = new List<SyntaxNode>(); // Literal, Identifier or Fn
}

public class CommentNode
{
    //public NodeType Type => NodeType.Comment;
    public string Comment { get; set; }
}

public class FunctionCallSourceArgument
{
    public string Literal { get; set; }
    public string Identifier { get; set; }
    public string LambdaFunction { get; set; }
}

internal class FunctionCallSource
{
    public string FunctionLooksLike { get; set; }
    public List<FunctionCallSourceArgument> Arguments { get; set; } = new List<FunctionCallSourceArgument>();
}

internal class ConstantSource
{
    public string Constant { get; set; }
}

internal class ParameterSource
{
    public string FunctionName { get; set; }
}

internal sealed class SymbolReference : IEquatable<SymbolReference>
{
    public string ScopeId { get; set; }
    public string SymbolName { get; set; }

    public bool Equals(SymbolReference other)
    {
        if (ReferenceEquals(other, null))
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return string.Equals(ScopeId, other.ScopeId) &&
               string.Equals(SymbolName, other.SymbolName);
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as SymbolReference);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + (ScopeId?.GetHashCode() ?? 0);
            hash = hash * 23 + (SymbolName?.GetHashCode() ?? 0);
            return hash;
        }
    }
}

internal class NodeContext
{

}

internal class TraverseActions
{
    public Action<CommentNode, NodeContext> OnComment { get; set; }
}


public static class ModuleExtensions
{
    /// <summary>
    /// Import name
    /// </summary>
    /// <param name="moduleDefinition"></param>
    /// <param name="source"></param>
    /// <param name="importName"></param>
    public static void ImportName(this Module moduleDefinition, string source, string importName)
    {
        moduleDefinition.Imports.TryGetValue(source, out Import import);
        if (import == null)
        {
            import = new Import();
        }

        import.Imports.Add(importName);
        moduleDefinition.Imports[source] = import;
    }

    /// <summary>
    /// Import default with name <paramref name="asName"/>
    /// </summary>
    /// <param name="moduleDefinition"></param>
    /// <param name="source"></param>
    /// <param name="asName"></param>
    public static void ImportDefault(this Module moduleDefinition, string source, string asName)
    {
        moduleDefinition.Imports.TryGetValue(source, out Import import);
        if (import == null)
        {
            import = new Import();
        }

        import.Default = asName;
        moduleDefinition.Imports[source] = import;
    }

    /// <summary>
    /// Side effect import 
    /// </summary>
    /// <param name="moduleDefinition"></param>
    /// <param name="source"></param>
    public static void ImportSideEffect(this Module moduleDefinition, string source)
    {
        moduleDefinition.Imports.TryGetValue(source, out Import import);
        if (import == null)
        {
            import = new Import();
        }

        import.SideEffect = true;
        moduleDefinition.Imports[source] = import;
    }

    internal static string Spaces(int indentLevel)
    {
        return new string(' ', indentLevel * 2);
    }

    public static string ToJs(this Module moduleDefinition, Metapsi.IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        //moduleDefinition = InlineModule(moduleDefinition);

        if (options == null) options = new ToJavaScriptOptions();

        StringBuilder outJs = new StringBuilder();

        List<SymbolReference> symbols = new List<SymbolReference>();

        foreach (var import in moduleDefinition.Imports)
        {
            var source = import.Key;

            var importDefinition = import.Value;

            if (!string.IsNullOrEmpty(importDefinition.Default))
            {
                outJs.AppendLine($"import {importDefinition.Default} from \"{source}\";");
            }

            if (importDefinition.Imports.Any())
            {
                List<string> importNames = new List<string>();
                foreach (var name in importDefinition.Imports)
                {
                    importNames.Add(name);
                }

                var joined = string.Join(", ", importNames);

                outJs.AppendLine($"import {{ {joined} }} from \"{source}\";");
            }

            if (importDefinition.SideEffect)
            {
                outJs.AppendLine($"import \"{source}\";");
            }
        }
        foreach (var node in moduleDefinition.Nodes)
        {
            outJs.AppendLine(node.ToJs(0, jsonSerializer, options));
        }

        return outJs.ToString();
    }

    public static NodeType GetNodeType(this SyntaxNode syntaxNode)
    {
        if (syntaxNode.Literal != null) return NodeType.Literal;
        if (syntaxNode.Identifier != null) return NodeType.Identifier;
        if (syntaxNode.Assignment != null) return NodeType.Assignment;
        if (syntaxNode.Fn != null) return NodeType.Fn;
        if (syntaxNode.Linq != null) return NodeType.Linq;
        if (syntaxNode.Call != null) return NodeType.Call;
        if (syntaxNode.Comment != null) return NodeType.Comment;

        throw new ArgumentException("Node type not supported");
    }

    public static string ToJs(this SyntaxNode syntaxNode, int indentLevel, Metapsi.IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        // This renders the node itself, which could be anywhere
        // Pass indent level, but don't use it for alignment here,
        // it will be used in the specific node output
        switch (syntaxNode.GetNodeType())
        {
            case NodeType.Literal:
                {
                    return jsonSerializer.ToLiteral(syntaxNode.Literal.Value);
                }
            case NodeType.Identifier:
                {
                    return syntaxNode.Identifier.Name;
                }
            case NodeType.Assignment:
                {
                    var assignment = syntaxNode.Assignment;
                    var typeComment = string.IsNullOrEmpty(assignment.DebugType) ? "" : $"/*{assignment.DebugType}*/ ";
                    return $"let {typeComment}{assignment.Name} = " + assignment.Node.ToJs(indentLevel, jsonSerializer, options);
                }
            case NodeType.Fn:
                {
                    return ToJs(syntaxNode.Fn, indentLevel, jsonSerializer, options);
                }
            case NodeType.Linq:
                {
                    return syntaxNode.Linq.Expr;
                }
            case NodeType.Call:
                {
                    return ToJs(syntaxNode.Call, indentLevel,jsonSerializer, options);
                }
            case NodeType.Comment:
                {
                    var commentNode = syntaxNode.Comment;
                    return $"// {commentNode.Comment}";
                }
            default:
                throw new NotSupportedException("Node type not supported");
        }
    }

    public static string ToJs(this FnNode fnNode, int indentLevel, Metapsi.IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        // This handles { ... } blocks, this is the place where alignment happens

        StringBuilder outJs = new StringBuilder();
        var parameters = string.Join(", ", fnNode.Parameters);
        var fnNameComment = string.IsNullOrEmpty(fnNode.DebugSource) ? "" : $"/*{fnNode.DebugSource}*/";
        outJs.AppendLine($"({parameters}) => {{ {fnNameComment}");
        foreach (var line in fnNode.Body)
        {
            outJs.AppendLine(Spaces(indentLevel + 1) + line.ToJs(indentLevel + 1, jsonSerializer, options));
        }

        if (fnNode.Return != null)
        {
            outJs.AppendLine($"{Spaces(indentLevel + 1)}return {fnNode.Return}");
        }

        outJs.Append(Spaces(indentLevel) + "}");

        return outJs.ToString();
    }

    public static string ToJs(this CallNode callNode, int indentLevel, IJsonSerializer jsonSerializer, ToJavaScriptOptions options)
    {
        StringBuilder outJs = new StringBuilder();
        if (callNode.Fn.GetNodeType() == NodeType.Fn)
        {
            outJs.Append("(" + ToJs(callNode.Fn.Fn, 0, jsonSerializer, options) + ")");
        }
        else if (callNode.Fn.GetNodeType() == NodeType.Identifier)
        {
            outJs.Append(callNode.Fn.Identifier.Name);
        }
        else if (callNode.Fn.GetNodeType() == NodeType.Linq)
        {
            outJs.Append("(" + ToJs(callNode.Fn, 0, jsonSerializer, options) + ")");
        }
        else throw new NotSupportedException($"Cannot call {callNode.Fn.GetNodeType()}");
        List<string> arguments = new List<string>();
        foreach (var argument in callNode.Arguments)
        {
            arguments.Add(argument.ToJs(indentLevel, jsonSerializer, options));
        }

        outJs.Append($"({string.Join(", ", arguments)})");
        return outJs.ToString();
    }
}