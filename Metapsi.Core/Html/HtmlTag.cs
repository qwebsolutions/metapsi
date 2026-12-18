using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Metapsi.Html;

namespace Metapsi;

public class HtmlTag : IHtmlNode, IVNode
{
    public string Tag { get; } = string.Empty;
    public IReadOnlyDictionary<string, string> Attributes => attributes;
    public IReadOnlyList<IHtmlNode> Children => children;

    private readonly Dictionary<string, string> attributes = new();
    private readonly List<IHtmlNode> children = new();

    public HtmlTag(string tag)
    {
        if (ContainsForbiddenNameChar(tag))
        {
            throw new ArgumentException($"Invalid tag name '{tag}'", nameof(tag));
        }
        this.Tag = tag;
    }

    public HtmlTag(string tag, IReadOnlyDictionary<string, string> attributes, IEnumerable<IHtmlNode> children) : this(tag)
    {
        foreach (var entry in attributes)
        {
            this.AddAttribute(entry.Key, entry.Value);
        }
        foreach (var child in children)
        {
            this.AddChild(child);
        }
    }

    public void AddAttribute(string name, string value)
    {
        if (ContainsForbiddenNameChar(name))
            throw new System.Exception($"Invalid attribute name '{name}'");
        this.attributes[name] = value;
    }

    public void AddChild(IHtmlNode htmlNode)
    {
        this.children.Add(htmlNode);
    }

    public override string ToString()
    {
        StringBuilder builder = new StringBuilder();

        builder.Append($"<{this.Tag}");
        foreach (var attribute in this.Attributes)
        {
            builder.Append($" {attribute.Key}=\"{attribute.Value}\"");
        }
        builder.Append(">");
        builder.Append($"[... {Children.Count} children ...]");

        // Do not append children, as this would make for
        // a bad debug experience, especially when investigating 
        // infinitely recursive children

        builder.AppendLine($"</{this.Tag}>");

        return builder.ToString();
    }

    public virtual string ToHtml(ToHtmlOptions toHtmlOptions)
    {
        StringBuilder builder = new StringBuilder();

        builder.Append($"<{this.Tag}");
        foreach (var attribute in this.Attributes)
        {
            var attributeValue = System.Net.WebUtility.HtmlEncode(attribute.Value);

            builder.Append($" {attribute.Key}=\"{attributeValue}\"");
        }
        builder.Append(">");

        if (!SelfClosing.Tags.Contains(this.Tag))
        {
            foreach (var child in this.Children)
            {
                if (child != null) // optional children are null
                {
                    builder.Append(child.ToHtml(toHtmlOptions));
                }
            }
            builder.Append($"</{this.Tag}>");
        }

        return builder.ToString();
    }

    public bool IsEquivalentTo(IHtmlNode other)
    {
        if (other == null) return false;
        var otherTag = other as HtmlTag;
        if (otherTag == null) return false;

        if (otherTag.Tag != this.Tag) return false;
        if (otherTag.Attributes.Count != this.Attributes.Count) return false;
        foreach (var otherTagAttribute in otherTag.Attributes)
        {
            if(!this.Attributes.TryGetValue(otherTagAttribute.Key, out var thisAttributeValue))
            {
                return false;
            }
            if (thisAttributeValue != otherTagAttribute.Value) return false;
        }

        if (otherTag.Children.Count != this.Children.Count) return false;

        for (int i = 0; i < otherTag.Children.Count; i++)
        {
            var thisChild = this.Children[i];
            if (thisChild == null) return false;
            var otherChild = otherTag.Children[i];
            if (otherChild == null) return false;
            if (!thisChild.IsEquivalentTo(otherChild)) return false;
        }

        return true;
    }

    private static bool IsForbiddenNameChar(char c)
    {
        if (c <= ' ') return true;                 // C0 controls, tab, LF, FF, CR, space, NUL
        if (c == 0x7F) return true;                // DEL
        switch (c)
        {
            case '/':
            case '>':
            case '<':
            case '=':
            case '"':
            case '\'':
            case '&':
                return true;
        }
        // Invisible / reordering characters: never legitimate in a name
        switch (CharUnicodeInfo.GetUnicodeCategory(c))
        {
            case UnicodeCategory.Control:
            case UnicodeCategory.Format:             // ZWJ, ZWNJ, bidi overrides, BOM
            case UnicodeCategory.LineSeparator:
            case UnicodeCategory.ParagraphSeparator:
            case UnicodeCategory.Surrogate:          // validated per code point below if ever needed
            case UnicodeCategory.OtherNotAssigned:
            case UnicodeCategory.PrivateUse:
                return true;
        }
        return false;
    }

    private static bool ContainsForbiddenNameChar(string name)
    {
        for (int i = 0; i < name.Length; i++)
        {
            if (IsForbiddenNameChar(name[i])) return true;
        }
        return false;
    }

    public static bool IsValidTagName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        if (!char.IsLetter(name[0])) return false;      // parser only opens a tag on a letter
        for (int i = 0; i < name.Length; i++)
        {
            if (IsForbiddenNameChar(name[i])) return false;
        }
        return true;
    }

    public static bool IsValidAttributeName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;

        // First char: anything that could read as syntax is out.
        // '-' alone would be fine for the tokenizer, but "-x" is never a real
        // attribute, and a leading digit isn't either; keep it to letters and
        // the prefixes frameworks actually use.
        char c0 = name[0];
        if (!(char.IsLetter(c0) || c0 == '_' || c0 == ':' || c0 == '@' || c0 == '*' || c0 == '#' || c0 == '[' || c0 == '('))
            return false;

        for (int i = 0; i < name.Length; i++)
        {
            if (IsForbiddenNameChar(name[i])) return false;
        }
        return true;
    }

    public static bool IsValidCssPropertyName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;

        char c0 = name[0];
        if (!(char.IsLetter(c0) || c0 == '-')) return false;

        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if (c <= ' ' || c == 0x7F) return false;              // controls, whitespace
            switch (c)
            {
                case ':':
                case ';':
                case '{':
                case '}':
                case '/':
                case '\\':
                case '"':
                case '\'':
                case '<':
                case '>':
                case '&':
                case '=':
                    return false;
            }
            var cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat == UnicodeCategory.Control || cat == UnicodeCategory.Format ||
                cat == UnicodeCategory.LineSeparator || cat == UnicodeCategory.ParagraphSeparator ||
                cat == UnicodeCategory.Surrogate || cat == UnicodeCategory.OtherNotAssigned ||
                cat == UnicodeCategory.PrivateUse)
                return false;
        }
        return true;
    }

    public static bool ContainsStyleEndTag(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        return text.ToLowerInvariant().Contains("</style");
    }

    public static bool ContainsScriptEndTag(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        var lower = text.ToLowerInvariant();
        return lower.Contains("</script") || lower.Contains("<!--");
    }
}
