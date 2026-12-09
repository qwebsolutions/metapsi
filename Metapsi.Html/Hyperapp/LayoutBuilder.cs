using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace Metapsi.Hyperapp
{
    //public interface ILayoutBuilder<TLayoutBuilder> : ITransformationsBuilder<TLayoutBuilder>

    //    where TLayoutBuilder : ILayoutBuilder<TLayoutBuilder>
    //{
    //    Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children);
    //    Var<IVNode> Text(Var<string> text);

    //    Var<IVNode> Optional(Var<bool> ifValue, System.Func<TLayoutBuilder, Var<IVNode>> buildControl);
    //    Var<List<TOut>> Map<TIn, TOut>(
    //        Var<List<TIn>> list,
    //        Func<TLayoutBuilder, Var<TIn>, Var<TOut>> transform);
    //}

    public interface ILayoutBuilder : ITransformationsBuilder<ILayoutBuilder>
    {
        Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children);
        Var<IVNode> Text(Var<string> text);

        Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl);
        Var<List<TOut>> Map<TIn, TOut>(
            Var<List<TIn>> list,
            Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform);
    }

    public class LayoutBuilder : SyntaxBuilderBase, ILayoutBuilder
    {
        public LayoutBuilder(ModuleBuilder b, List<SyntaxNode> nodes) : base(b, nodes) { }

        Var<IVNode> ILayoutBuilder.Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
        {
            return this.Tag<TTag>(tagName, (PropsBuilder<TTag> b) => setProps(b), children);
        }

        public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<PropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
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
            return this.If(
                ifValue,
                b => b.Call(buildControl),
                b => b.H(ViewBuilder.VoidNodeTag));
        }

        public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<LayoutBuilder, Var<TIn>, Var<TOut>> transform)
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

        public Var<TResult> If<TResult>(Var<bool> check, Func<LayoutBuilder, Var<TResult>> ifTrue, Func<LayoutBuilder, Var<TResult>> ifFalse)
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

    public static partial class LayoutBuilderExtensions
    {
        public static Var<bool> Not(this ILambdaExpressionBuilder b, Var<bool> value)
        {
            return b.Get(value, x => !x);
        }

        public static Var<IVNode> Text(this ILayoutBuilder b, string text)
        {
            return b.Text(b.Const(text));
        }

        //public static Var<IVNode> Text<TB>(this ILayoutBuilder<TB> b, string text)
        //    where TB : ILayoutBuilder<TB>
        //{
        //    return b.Text(b.Const(text));
        //}

        public static Var<IVNode> Tag<TTag>(this ILayoutBuilder b, string tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
        {
            return b.Tag(b.Const(tagName), setProps, children);
        }

        //public static Var<IVNode> Optional(this LayoutBuilder b, Var<bool> ifValue, System.Func<LayoutBuilder, Var<IVNode>> buildControl)
        //{
        //    return b.If(
        //        ifValue,
        //        b => b.Call(buildControl),
        //        b => b.H(ViewBuilder.VoidNodeTag));
        //}

        //public static Var<IVNode> Text(this ILayoutBuilder b, string text)
        //{
        //    return b.Text(b.Const(text));
        //}
    }
}
