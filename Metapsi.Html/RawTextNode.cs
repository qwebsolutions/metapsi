namespace Metapsi.Html;

/// <summary>
/// Node with no content escaping. Use with caution.
/// </summary>
/// <remarks>
/// It should be rarely used, but valid cases exist, like pre-validated markdown or direct-conversion tools.
/// </remarks>
public class RawTextNode : IHtmlNode
{
    private readonly string text;

    private RawTextNode(string text)
    {
        this.text = text;
    }

    public bool IsEquivalentTo(IHtmlNode other)
    {
        if (other == null) return false;
        RawTextNode otherRawTextNode = other as RawTextNode;
        if (otherRawTextNode == null)
            return false;
        return this.text == otherRawTextNode.text;
    }

    public string ToHtml(ToHtmlOptions options)
    {
        return this.text;
    }

    /// <summary>
    /// The constructor for <see cref="RawTextNode"/> named as a reminder that the content is not escaped.
    /// </summary>
    /// <param name="content"></param>
    /// <returns></returns>
    public static RawTextNode Unsafe(string content)
    {
        return new RawTextNode(content);
    }
}