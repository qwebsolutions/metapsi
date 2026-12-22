using Metapsi.Html;

namespace Metapsi;

/// <summary>
/// A node is any html content on the page, both tags and text
/// </summary>
public interface IHtmlNode : IVNode
{
    string ToHtml(ToHtmlOptions options);
    bool IsEquivalentTo(IHtmlNode other);
}
