using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Metapsi.Html;

public abstract class DocumentTemplate
{
    public IHtmlNode Render() {  return null; }

    public abstract void SetHtmlAttributes(AttributesBuilder<HtmlHtml> b);
    public abstract IHtmlNode BuildBody(AttributesBuilder<HtmlBody> b, params IHtmlNode[] children);
}

public class ServerVar<T> : Var<T>
{
    public ServerVar(T value)
    {
        this.ServerSideValue = value;
    }
    public T ServerSideValue { get; private set; }
}

public class AttributesBuilder : IHtmlPropsBuilder
{
    private readonly IDependencyResolver dependencyResolver;
    private readonly IResourceResolver resourceResolver;

    public AttributesBuilder(IDependencyResolver dependencyResolver, IResourceResolver resolver)
    {
        this.dependencyResolver = dependencyResolver;
        this.resourceResolver = resolver;
    }

    public IReadOnlyDictionary<string, string> Attributes => attributes;

    readonly Dictionary<string, string> styles = new Dictionary<string, string>();
    readonly HtmlAttributes attributes = new();

    public void Require(IDependency dependency)
    {
        this.dependencyResolver.Import(dependency);
    }

    public string ResolvePath(IResource resource)
    {
        return this.resourceResolver.ResolvePath(resource);
    }

    public void AddClass(string className)
    {
        string previousClass = "";
        if (this.attributes.ContainsKey("class"))
        {
            previousClass = this.attributes["class"];
        }

        this.SetAttribute("class", previousClass + " " + className);
    }

    public void AddStyle(string property, string value)
    {
        if (!HtmlTag.IsValidCssPropertyName(property))
        {
            throw new ArgumentException($"Invalid CSS property name '{property}'", nameof(property));
        }
        this.styles[property] = value;
        this.attributes["style"] = string.Join(";", this.styles.Select(x => $"{x.Key}:{x.Value}"));
    }

    public void AddStyle(string property, Var<string> value)
    {
        this.AddStyle(property, (value as ServerVar<string>).ServerSideValue);
    }

    public IHtmlPropsBuilder<TElement> ForElement<TElement>()
    {
        return new AttributesBuilder<TElement>(this.dependencyResolver, this.resourceResolver)
        {
        };
    }

    /// <summary>
    /// Sets attribute to value
    /// </summary>
    /// <param name="attributeName"></param>
    /// <param name="attributeValue"></param>
    public void SetAttribute(string attributeName, string attributeValue)
    {
        if (!HtmlTag.IsValidAttributeName(attributeName))
        {
            throw new ArgumentException($"Invalid attribute name '{attributeName}'", nameof(attributeName));
        }
        this.attributes[attributeName] = attributeValue;
    }

    /// <summary>
    /// Boolean attribute, has no value (is set if it exists)
    /// </summary>
    /// <typeparam name="TTag"></typeparam>
    /// <param name="b"></param>
    /// <param name="attributeName"></param>
    public void SetAttribute(string attributeName)
    {
        if (!HtmlTag.IsValidAttributeName(attributeName))
        {
            throw new ArgumentException($"Invalid attribute name '{attributeName}'", nameof(attributeName));
        }
        this.attributes[attributeName] = "";
    }

    //public void MergeAttributes(IHtmlProps htmlAttributes)
    //{
    //    var newAttributes = htmlAttributes as HtmlAttributes;
    //    foreach (var newAttribute in newAttributes)
    //    {
    //        this._attributes[newAttribute.Key] = newAttribute.Value;
    //    }
    //}

    Syntax.Var<IHtmlProps> IHtmlPropsBuilder.GetProps()
    {
        return new ServerVar<IHtmlProps>(this.attributes);
    }
}

public class AttributesBuilder<TTag> : AttributesBuilder, IHtmlPropsBuilder<TTag>
{
    public AttributesBuilder(IDependencyResolver dependencyResolver, IResourceResolver resourceResolver) : base(dependencyResolver, resourceResolver)
    {

    }
}

public static class AttributesBuilderExtensions
{

    public static void SetClass<TTag>(this AttributesBuilder<TTag> b, string className)
    {
        b.SetAttribute("class", className);
    }

    public static void SetStyle<TTag>(this AttributesBuilder<TTag> b, string styles)
    {
        b.SetAttribute("style", styles);
    }
}