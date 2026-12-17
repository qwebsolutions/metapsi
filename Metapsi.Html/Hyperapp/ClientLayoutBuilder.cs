using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Metapsi.Html;

public class ClientLayoutBuilder : SyntaxBuilderBase, ILayoutBuilder
{
    public ClientLayoutBuilder(ModuleBuilder b, List<SyntaxNode> nodes) : base(b, nodes) { }

    Var<IVNode> ILayoutBuilder.Tag<TTag>(Var<string> tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag<TTag>(tagName, (HtmlPropsBuilder<TTag> b) => setProps(b), children);
    }

    Var<IVNode> ILayoutBuilder.Tag<TTag>(string tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag(this.Const(tagName), setProps, children);
    }

    public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<HtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        var props = this.NewObj<object>().As<TTag>();
        var thisSyntaxBuilder = this as ISyntaxBuilder;
        var propsBuilder = new HtmlPropsBuilder<TTag>(thisSyntaxBuilder.ModuleBuilder, thisSyntaxBuilder.GetNodes(), props);
        if (setProps != null)
        {
            setProps(propsBuilder);
        }

        var vNode = Hyperapp.ExternalFunctions.H(
            this,
            tagName,
            props.As<object>(),
            children);

        return vNode;
    }

    public Var<IVNode> Tag<TTag>(string tagName, Action<HtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
    {
        return this.Tag(this.Const(tagName), setProps, children);
    }

    public Var<IVNode> Text(Var<string> text)
    {
        return Hyperapp.ExternalFunctions.Text(this, text);
    }

    public Var<IVNode> Text(string text)
    {
        return this.Text(this.Const(text));
    }

    public Var<IVNode> Optional(Var<bool> ifValue, System.Func<ClientLayoutBuilder, Var<IVNode>> buildControl)
    {
        return this.If(
            ifValue,
            b => b.Call(buildControl),
            b => Hyperapp.ExternalFunctions.H(b, Hyperapp.ExternalFunctions.VoidNodeTag));
    }

    public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<ClientLayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        return Core.Map(this, list, transform);
    }

    public Var<T> Const<T>(T value)
    {
        return SyntaxBuilderExtensions.Const(this, value);
    }

    public Var<List<T>> List<T>(IEnumerable<Var<T>> values)
    {
        return Metapsi.Syntax.Core.List<T>(this, values);
    }

    public Var<TResult> If<TResult>(Var<bool> check, Func<ClientLayoutBuilder, Var<TResult>> ifTrue, Func<ClientLayoutBuilder, Var<TResult>> ifFalse)
    {
        return Core.If(this, check, ifTrue, ifFalse);
    }

    public Var<TResult> Get<TInput1, TResult>(Var<TInput1> input, Expression<Func<TInput1, TResult>> expression)
    {
        return Core.GetLax(this, expression, input).As<TResult>();
    }

    public Var<TResult> Get<TInput1, TInput2, TResult>(Var<TInput1> input1, Var<TInput2> input2, Expression<Func<TInput1, TInput2, TResult>> expression)
    {
        return Core.GetLax(this, expression, input1, input2).As<TResult>();
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Expression<Func<TInput1, TInput2, TInput3, TResult>> expression)
    {
        return Core.GetLax(this, expression, input1, input2, input3).As<TResult>();
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression)
    {
        return Core.GetLax(this, expression, input1, input2, input3, input4).As<TResult>();
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression)
    {
        return Core.GetLax(this, expression, input1, input2, input3, input4, input5).As<TResult>();
    }

    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Var<TInput6> input6, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression)
    {
        return Core.GetLax(this, expression, input1, input2, input3, input4, input5, input6).As<TResult>();
    }

    public Var<bool> HasValue(Var<string> v)
    {
        return Core.HasValue(this, v);
    }

    public Var<bool> HasObject<T>(Var<T> v)
    {
        return Core.HasObject(this, v);
    }

    Var<IVNode> ILayoutBuilder.Optional(Var<bool> ifValue, Func<ILayoutBuilder, Var<IVNode>> buildControl)
    {
        return this.Optional(ifValue, buildControl);
    }

    Var<List<TOut>> ILayoutBuilder.Map<TIn, TOut>(Var<List<TIn>> list, Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform)
    {
        return this.Map(list, transform);
    }

    Var<TResult> IIfExpressionBuilder<ILayoutBuilder>.If<TResult>(Var<bool> check, Func<ILayoutBuilder, Var<TResult>> ifTrue, Func<ILayoutBuilder, Var<TResult>> ifFalse)
    {
        return this.If(check, ifTrue, ifFalse);
    }
}

public static partial class ClientLayoutBuilderExtensions
{
    public static Var<IVNode> Tag<TTag>(this Metapsi.Html.ClientLayoutBuilder b, string tagName, System.Action<Metapsi.Syntax.HtmlPropsBuilder<TTag>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag(tagName, buildProps, b.List(children));
    }

    public static Var<IVNode> Tag<TTag>(this Metapsi.Html.ClientLayoutBuilder b, Var<string> tagName, System.Action<Metapsi.Syntax.HtmlPropsBuilder<TTag>> buildProps, params Metapsi.Syntax.Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag<TTag>(tagName, buildProps, b.List(children));
    }

    public static Var<bool> Not(this ILambdaExpressionBuilder b, Var<bool> value)
    {
        return b.Get(value, x => !x);
    }

}
