namespace Metapsi.Html;

public class HtmlText : IHtmlNode, IVNode
{
    public string Text { get; } = string.Empty;

    public HtmlText(string text)
    {
        this.Text = text;
    }

    public override string ToString()
    {
        return this.Text;
    }

    public string ToHtml(ToHtmlOptions options)
    {
        return System.Net.WebUtility.HtmlEncode(this.Text);
    }

    public bool IsEquivalentTo(IHtmlNode other)
    {
        if (other == null) return false;
        HtmlText otherText = other as HtmlText;
        if (otherText == null) return false;
        return this.Text == otherText.Text;
    }
}
