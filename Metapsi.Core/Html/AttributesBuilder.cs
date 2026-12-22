using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi;

public class AttributesBuilder : IAttributesBuilder, IHasDependencyRequirements
{
    private readonly RequiredDependenciesTracker requiredDependenciesTracker = new RequiredDependenciesTracker();

    internal AttributesBuilder(IResourcePathResolver resolver, IHasher hasher)
    {
        this.ResourcePathResolver = resolver;
        this.Hasher = hasher;
    }

    public IReadOnlyDictionary<string, string> Attributes => attributes;

    readonly Dictionary<string, string> styles = new Dictionary<string, string>();
    readonly Dictionary<string, string> attributes = new();

    public void Require(IDependency dependency)
    {
        this.requiredDependenciesTracker.Require(dependency);
    }

    public IReadOnlyList<IDependency> RequiredDependencies => requiredDependenciesTracker.RequiredDependencies;

    public IResourcePathResolver ResourcePathResolver { get; }
    public IHasher Hasher { get; }

    public string ResolvePath(ResourceIdentifier resource)
    {
        return this.ResourcePathResolver.ResolvePath(resource);
    }

    public void AddClass(string className)
    {
        className = className.Trim();
        if (this.attributes.ContainsKey("class"))
        {
            var previousClass = this.attributes["class"];
            this.attributes["class"] = previousClass + " " + className;
        }
        else
        {
            this.attributes["class"] = className;
        }
    }

    public void AddClass(Var<string> className)
    {
        var serverClassVar = className as ServerVar<string>;
        if (serverClassVar == null)
        {
            throw new Exception($"{nameof(AttributesBuilder)}.{nameof(AddClass)} only works with {nameof(ServerVar<string>)}");
        }

        this.AddClass(serverClassVar.ServerSideValue);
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

    public void AddStyle(Var<string> property, Var<string> value)
    {
        var serverPropertyVar = property as ServerVar<string>;
        if (serverPropertyVar == null)
        {
            throw new Exception($"AttributesBuilder only works with {nameof(ServerVar<string>)}");
        }

        var serverValueVar = value as ServerVar<string>;
        if (serverValueVar == null)
        {
            throw new Exception($"AttributesBuilder only works with {nameof(ServerVar<string>)}");
        }

        this.AddStyle(serverPropertyVar.ServerSideValue, serverValueVar.ServerSideValue);
    }

    //public void AddStyle(string property, Var<string> value)
    //{
    //    this.AddStyle(property, (value as ServerVar<string>).ServerSideValue);
    //}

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
        this.SetAttribute(attributeName, string.Empty);
    }

    public void SetAttribute(string attributeName, int value)
    {
        this.SetAttribute(attributeName, value.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    public void SetAttribute(string attributeName, bool value)
    {
        if (value)
        {
            this.SetAttribute(attributeName);
        }
        else
        {
            this.attributes.Remove(attributeName);
        }
    }

    private T GetValue<T>(Var<T> fromVariable)
    {
        ServerVar<T> serverVariable = fromVariable as ServerVar<T>;
        if (serverVariable == null)
        {
            throw new Exception($"{nameof(AttributesBuilder)} can only work with {typeof(ServerVar<>).Name}");
        }

        return serverVariable.ServerSideValue;
    }

    public Var<TResult> Get<TInput, TResult>(Var<TInput> input, Expression<Func<TInput, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input)));
    }

    public Var<TResult> Get<TInput1, TInput2, TResult>(Var<TInput1> input1, Var<TInput2> input2, Expression<Func<TInput1, TInput2, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Expression<Func<TInput1, TInput2, TInput3, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4), GetValue(input5)));
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Var<TInput6> input6, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression)
    {
        return new ServerVar<TResult>(expression.Compile()(GetValue(input1), GetValue(input2), GetValue(input3), GetValue(input4), GetValue(input5), GetValue(input6)));
    }

    public Var<bool> HasValue(Var<string> v)
    {
        return new ServerVar<bool>(!string.IsNullOrEmpty(GetValue(v)));
    }

    public Var<bool> HasObject<T>(Var<T> v)
    {
        return new ServerVar<bool>(GetValue(v) != null);
    }

    public void SetAttribute(Var<string> attribute, Var<string> value)
    {
        this.SetAttribute(GetValue(attribute), GetValue(value));
    }

    public void SetAttribute(Var<string> attribute, Var<int> value)
    {
        var intValue = GetValue(value);
        this.SetAttribute(GetValue(attribute), intValue);
    }

    public void SetAttribute(Var<string> attribute, Var<bool> value)
    {
        this.SetAttribute(GetValue(attribute), GetValue(value));
    }

    public Var<T> Const<T>(T value)
    {
        return new ServerVar<T>(value);
    }
}


public class AttributesBuilder<TTag> : AttributesBuilder, IAttributesBuilder<TTag>
{
    internal AttributesBuilder(IResourcePathResolver resourceResolver, IHasher hasher) : base(resourceResolver, hasher)
    {

    }
}