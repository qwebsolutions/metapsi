using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi;

public class ServerLayoutBuilder : ILayoutBuilder, ICanRequireDependency, IHasDependencyRequirements
{
    public readonly HtmlBuilder HtmlBuilder;

    public IReadOnlyList<IDependency> RequiredDependencies => HtmlBuilder.RequiredDependencies;

    public IResourcePathResolver ResourcePathResolver => this.HtmlBuilder.ResourcePathResolver;

    public IHasher Hasher => this.HtmlBuilder.Hasher;

    public ServerLayoutBuilder(HtmlBuilder htmlBuilder)
    {
        this.HtmlBuilder = htmlBuilder;
    }

    private T GetValue<T>(Var<T> fromVariable)
    {
        ServerVar<T> serverVariable = fromVariable as ServerVar<T>;
        if (serverVariable == null)
        {
            throw new Exception($"{this.GetType().Name} can only work with {typeof(ServerVar<>).Name}");
        }

        return serverVariable.ServerSideValue;
    }

    public Var<T> Const<T>(T value)
    {
        return new ServerVar<T>(value);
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

    public Var<List<T>> List<T>(IEnumerable<Var<T>> items)
    {
        var list = items.Cast<ServerVar<T>>().Select(x => x.ServerSideValue).ToList();
        return new ServerVar<List<T>>(list);
    }

    public Var<IVNode> Text(Var<string> text)
    {
        return this.Text(GetValue(text));
    }

    public Var<IVNode> Text(string text)
    {
        return new ServerVar<IVNode>(new HtmlText(text));
    }

    public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<AttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag(GetValue(tagName), setProps, children);
    }

    public Var<IVNode> Tag<TTag>(string tagName, Action<AttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        AttributesBuilder<TTag> attributesBuilder = new AttributesBuilder<TTag>(HtmlBuilder.ResourcePathResolver, this.Hasher);
        if (setProps != null)
        {
            setProps(attributesBuilder);
        }

        HtmlBuilder.RequireAll(attributesBuilder);

        return new ServerVar<IVNode>(new HtmlTag(tagName, attributesBuilder.Attributes, GetValue(children).Cast<IHtmlNode>()));
    }

    Var<IVNode> ILayoutBuilder.Tag<TTag>(Var<string> tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag<TTag>(tagName, setProps, children);
    }

    Var<IVNode> ILayoutBuilder.Tag<TTag>(string tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag<TTag>(tagName, setProps, children);
    }

    public Var<IVNode> Optional(Var<bool> ifValue, Func<ServerLayoutBuilder, Var<IVNode>> buildControl)
    {
        var isTrue = GetValue(ifValue);
        return isTrue ? buildControl(this) : this.Text(this.Const(string.Empty));
    }

    Var<IVNode> ILayoutBuilder.Optional(Var<bool> ifValue, Func<ILayoutBuilder, Var<IVNode>> buildControl)
    {
        return this.Optional(ifValue, buildControl);
    }

    public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<ServerLayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        var inputItems = GetValue(list);
        var transformedVars = inputItems.Select(input => transform(this, new ServerVar<TIn>(input))).ToList();
        var outputItems = transformedVars.Select(x => GetValue(x)).ToList();
        return new ServerVar<List<TOut>>(outputItems);
    }

    Var<List<TOut>> ILayoutBuilder.Map<TIn, TOut>(Var<List<TIn>> list, Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        return this.Map(list, transform);
    }

    public Var<TResult> If<TResult>(Var<bool> check, Func<ServerLayoutBuilder, Var<TResult>> ifTrue, Func<ServerLayoutBuilder, Var<TResult>> ifFalse)
    {
        var isTrue = GetValue(check);
        return isTrue ? ifTrue(this) : ifFalse(this);
    }

    Var<TResult> IIfExpressionBuilder<ILayoutBuilder>.If<TResult>(Var<bool> check, Func<ILayoutBuilder, Var<TResult>> ifTrue, Func<ILayoutBuilder, Var<TResult>> ifFalse)
    {
        return this.If(check, ifTrue, ifFalse);
    }

    public void Require(IDependency dependency)
    {
        this.HtmlBuilder.Require(dependency);
    }
}

public static class ServerLayoutBuilderExtensions
{
    public static Var<IVNode> Tag<TTag>(this ServerLayoutBuilder b, string tagName, Action<AttributesBuilder<TTag>> buildAttributes, params Metapsi.Var<IVNode>[] children)
    {
        return b.Tag(tagName, buildAttributes, b.List(children));
    }

    public static Var<IVNode> Tag<TTag>(this ServerLayoutBuilder b, Var<string> tagName, Action<AttributesBuilder<TTag>> buildAttributes, params Metapsi.Var<IVNode>[] children)
    {
        return b.Tag(tagName, buildAttributes, b.List(children));
    }
}