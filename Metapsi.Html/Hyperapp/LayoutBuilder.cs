using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi.Hyperapp
{
    public interface IGetVarExpressionBuilder
    {
        Var<TResult> Get<TInput, TResult>(
            Var<TInput> input,
            Expression<Func<TInput, TResult>> expression);
    }

    public interface IGetExpressionBuilder
    {
        TResult Get<TInput, TResult>(
            TInput input,
            Expression<Func<TInput, TResult>> expression);
    }

    public interface ILayoutBuilder: IIfExpressionBuilder<ILayoutBuilder>
    {
        Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children);
        Var<IVNode> Text(Var<string> text);
        Var<T> Const<T>(T value);

        Var<TResult> Get<TInput, TResult>(
            Var<TInput> input,
            Expression<Func<TInput, TResult>> expression);
        Var<List<T>> ToList<T>(IEnumerable<Var<T>> items);

        Var<string> AsString<T>(Var<T> value);

        Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl);
        Var<List<TOut>> Map<TIn, TOut>(
            Var<List<TIn>> list,
            Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform);

        Var<List<T>> List<T>(params Var<T>[] values);
    }

    public class LayoutBuilder : SyntaxBuilder, ILayoutBuilder
    {
        public LayoutBuilder(ModuleBuilder b, List<SyntaxNode> nodes) : base(b, nodes) { }

        public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
        {
            var props = this.NewObj<object>().As<TTag>();
            var thisSyntaxBuilder = this as ISyntaxBuilder;
            var propsBuilder = new PropsBuilder<TTag>(thisSyntaxBuilder.ModuleBuilder, thisSyntaxBuilder.GetNodes(), props);
            if (setProps != null)
            {
                setProps(propsBuilder);
            }

            var vNode = ExternalFunctions.H(
                this,
                tagName,
                props.As<object>(),
                children);

            return vNode;
        }

        public Var<IVNode> Text(Var<string> text)
        {
            return ExternalFunctions.Text(this, text);
        }

        public Var<IVNode> Optional(Var<bool> ifValue, System.Func<LayoutBuilder, Var<IVNode>> buildControl)
        {
            return LayoutBuilderExtensions.Optional(this, ifValue, buildControl);
        }

        public Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl)
        {
            return LayoutBuilderExtensions.Optional(this, ifValue, buildControl);
        }

        public Var<T> Const<T>(T value)
        {
            return SyntaxBuilderExtensions.Const(this, value);
        }

        public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform)
        {
            var fn = this.Def<LayoutBuilder, TIn,TOut>(transform);
            return this.On(list, b => b.Call<List<TOut>>("map", fn));
        }

        public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<LayoutBuilder, Var<TIn>, Var<TOut>> transform)
        {
            return Core.Map(this, list, transform);
        }

        public Var<TResult> Get<TInput, TResult>(Var<TInput> input, Expression<Func<TInput, TResult>> expression)
        {
            return Core.Get(this, input, expression);
        }

        public Var<List<T>> ToList<T>(IEnumerable<Var<T>> items)
        {
            return Core.List(this, items);
        }

        public Var<string> AsString<T>(Var<T> value)
        {
            return Core.AsString(this, value);
        }

        public Var<TResult> If<TResult>(Var<bool> check, Func<LayoutBuilder, Var<TResult>> ifTrue, Func<LayoutBuilder, Var<TResult>> ifFalse)
        {
            return Core.If(this, check, ifTrue, ifFalse);
        }

        public Var<TResult> If<TResult>(Var<bool> check, Func<ILayoutBuilder, Var<TResult>> ifTrue, Func<ILayoutBuilder, Var<TResult>> ifFalse)
        {
            return this.If(
                check,
                (LayoutBuilder b) => ifTrue(b),
                (LayoutBuilder b) => ifFalse(b));
        }

        public Var<TResult> Switch<TResult, TInput>(Var<TInput> v, Func<ILayoutBuilder, Var<TResult>> @default, params (TInput, Func<ILayoutBuilder, Var<TResult>>)[] cases)
        {
            return this.Switch(
                v,
                (LayoutBuilder b) => @default(b),
                cases.Select<
                    (TInput, Func<ILayoutBuilder, Var<TResult>>), 
                    (TInput, Func<LayoutBuilder, Var<TResult>>)>(c => (c.Item1, (LayoutBuilder b) => c.Item2(b))).ToArray());
        }

        public Var<TResult> Switch<TResult, TInput>(Var<TInput> v, Func<LayoutBuilder, Var<TResult>> @default, params (TInput, Func<LayoutBuilder, Var<TResult>>)[] cases)
        {
            return Core.Switch(this, v, @default, cases);
        }

        public Var<List<T>> List<T>(params Var<T>[] values)
        {
            return Metapsi.Syntax.Core.List<T>(this, values);
        }
    }

    public static partial class LayoutBuilderExtensions
    {
        public static Var<IVNode> Tag<TTag>(this ILayoutBuilder b, string tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
        {
            return b.Tag(b.Const(tagName), setProps, children);
        }

        public static Var<IVNode> Optional(this LayoutBuilder b, Var<bool> ifValue, System.Func<LayoutBuilder, Var<IVNode>> buildControl)
        {
            return b.If(
                ifValue,
                b => b.Call(buildControl),
                b => b.H(ViewBuilder.VoidNodeTag));
        }

        public static Var<IVNode> Text(this ILayoutBuilder b, string text)
        {
            return b.Text(b.Const(text));
        }
    }
}
