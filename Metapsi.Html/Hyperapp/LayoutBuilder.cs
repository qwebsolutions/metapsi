using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Metapsi.Hyperapp
{
    public interface ILayoutBuilder<TLayoutBuilder> :
        IConstBuilder<TLayoutBuilder>,
        IListBuilder<TLayoutBuilder>,
        IIfExpressionBuilder<TLayoutBuilder>,
        ILambdaExpressionBuilder<TLayoutBuilder>
        where TLayoutBuilder : ILayoutBuilder<TLayoutBuilder>
    {
        Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children);
        Var<IVNode> Text(Var<string> text);

        Var<IVNode> Optional(Var<bool> ifValue, System.Func<TLayoutBuilder, Var<IVNode>> buildControl);
        Var<List<TOut>> Map<TIn, TOut>(
            Var<List<TIn>> list,
            Func<TLayoutBuilder, Var<TIn>, Var<TOut>> transform);
    }

    //public interface ILayoutBuilder: IIfExpressionBuilder<ILayoutBuilder>
    //{
        
    //    Var<T> Const<T>(T value);

    //    Var<TResult> Get<TInput, TResult>(
    //        Var<TInput> input,
    //        Expression<Func<TInput, TResult>> expression);
    //    Var<List<T>> ToList<T>(IEnumerable<Var<T>> items);

    //    Var<string> AsString<T>(Var<T> value);

    //    Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl);
    //    Var<List<TOut>> Map<TIn, TOut>(
    //        Var<List<TIn>> list,
    //        Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform);

    //    Var<List<T>> List<T>(params Var<T>[] values);
    //}

    public class LayoutBuilder : SyntaxBuilder, ILayoutBuilder<LayoutBuilder>
    {
        public LayoutBuilder(ModuleBuilder b, List<SyntaxNode> nodes) : base(b, nodes) { }

        Var<IVNode> ILayoutBuilder<LayoutBuilder>.Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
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
    }

    public static partial class LayoutBuilderExtensions
    {
        //public static Var<IVNode> Tag<TTag>(this ILayoutBuilder b, string tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
        //{
        //    return b.Tag(b.Const(tagName), setProps, children);
        //}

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
