using System.Collections.Generic;

namespace Metapsi.Syntax;

public class SyntaxBuilderBase : ISyntaxBuilder, ICanRequireDependency, ICanResolveResourcePath
{
    private ModuleBuilder moduleBuilder;
    private List<SyntaxNode> nodes { get; set; } = new List<SyntaxNode>();

    ModuleBuilder ISyntaxBuilder.ModuleBuilder => this.moduleBuilder;

    public IResourcePathResolver ResourcePathResolver => this.moduleBuilder.ResourcePathResolver;

    public IHasher Hasher => this.moduleBuilder.Hasher;

    public SyntaxBuilderBase(ModuleBuilder moduleBuilder, List<SyntaxNode> nodes)
    {
        this.moduleBuilder = moduleBuilder;
        this.nodes = nodes;
    }

    void ISyntaxBuilder.AddSyntaxNode(SyntaxNode syntaxNode)
    {
        this.nodes.Add(syntaxNode);
    }

    List<SyntaxNode> ISyntaxBuilder.GetNodes()
    {
        return this.nodes;
    }

    public string ResolvePath(ResourceIdentifier resource)
    {
        return moduleBuilder.ResourcePathResolver.ResolvePath(resource);
    }

    public void Require(IDependency dependency)
    {
        moduleBuilder.Require(dependency);
    }
}
