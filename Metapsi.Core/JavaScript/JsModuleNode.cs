using Metapsi.Syntax;

namespace Metapsi.Html;

public class JsModuleNode : IHtmlNode
{
    public Module Module { get; set; }

    public bool IsEquivalentTo(IHtmlNode other)
    {
        if (other == null)
            return false;
        JsModuleNode otherModuleNode = other as JsModuleNode;
        if (otherModuleNode == null) return false;
        return this.Module == otherModuleNode.Module;
    }

    public string ToHtml(ToHtmlOptions options)
    {
        return this.Module.ToJs(options.JsonSerializer, options.ToJavaScriptOptions);
    }
}


