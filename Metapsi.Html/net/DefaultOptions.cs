namespace Metapsi;

public static class Default
{
    public static readonly IJsonSerializer JsonSerializer = new Metapsi.Serializer();
    public static readonly IHasher Hasher = new Hasher();
    public static readonly ToJavaScriptOptions ToJavaScriptOptions = new ToJavaScriptOptions();
    public static readonly ToCssOptions ToCssOptions = new ToCssOptions();

    public static readonly ToHtmlOptions ToHtmlOptions = new ToHtmlOptions(
        Metapsi.Default.JsonSerializer,
        Metapsi.Default.ToJavaScriptOptions,
        Metapsi.Default.ToCssOptions);
}

public static class HtmlNodeExtensions
{
    public static string ToHtml(this Metapsi.Html.IHtmlNode htmlNode)
    {
        return htmlNode.ToHtml(Default.ToHtmlOptions);
    }
}
