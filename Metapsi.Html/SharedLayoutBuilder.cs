using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Metapsi.Html;

//public class SharedLayoutBuilder : ILayoutBuilder<SharedLayoutBuilder>
//{
//    private readonly HtmlBuilder serverSide;
//    private readonly LayoutBuilder clientSide;

//    public SharedLayoutBuilder(HtmlBuilder serverSide)
//    {
//        this.serverSide = serverSide;
//    }

//    public SharedLayoutBuilder(LayoutBuilder clientSide)
//    {
//        this.clientSide = clientSide;
//    }

//    public Var<T> Const<T>(T value)
//    {
//        return serverSide != null ? serverSide.Const(value) : clientSide.Const(value);
//    }

//    public Var<TResult> Get<TInput, TResult>(Var<TInput> input, Expression<Func<TInput, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input, expression) : clientSide.Get(input, expression);
//    }

//    public Var<TResult> Get<TInput1, TInput2, TResult>(Var<TInput1> input1, Var<TInput2> input2, Expression<Func<TInput1, TInput2, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input1, input2, expression) : clientSide.Get(input1, input2, expression);
//    }

//    public Var<TResult> Get<TInput1, TInput2, TInput3, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Expression<Func<TInput1, TInput2, TInput3, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input1, input2, input3, expression) : clientSide.Get(input1, input2, input3, expression);
//    }

//    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Expression<Func<TInput1, TInput2, TInput3, TInput4, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input1, input2, input3, input4, expression) : clientSide.Get(input1, input2, input3, input4, expression);
//    }

//    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input1, input2, input3, input4, input5, expression) : clientSide.Get(input1, input2, input3, input4, input5, expression);
//    }

//    public Var<TResult> Get<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>(Var<TInput1> input1, Var<TInput2> input2, Var<TInput3> input3, Var<TInput4> input4, Var<TInput5> input5, Var<TInput6> input6, Expression<Func<TInput1, TInput2, TInput3, TInput4, TInput5, TInput6, TResult>> expression)
//    {
//        return serverSide != null ? serverSide.Get(input1, input2, input3, input4, input5, input6, expression) : clientSide.Get(input1, input2, input3, input4, input5, input6, expression);
//    }

//    public Var<TResult> If<TResult>(Var<bool> check, Func<SharedLayoutBuilder, Var<TResult>> ifTrue, Func<SharedLayoutBuilder, Var<TResult>> ifFalse)
//    {
//        return serverSide != null 
//            ? serverSide.If(
//                check,
//                b => ifTrue(new SharedLayoutBuilder(b)),
//                b => ifFalse(new SharedLayoutBuilder(b)))
//            : clientSide.If(check, b => ifTrue(new SharedLayoutBuilder(b)), b => ifFalse(new SharedLayoutBuilder(b)));
//    }

//    public Var<List<T>> List<T>(IEnumerable<Var<T>> items)
//    {
//        return serverSide != null ? serverSide.List(items) : clientSide.List(items);
//    }

//    public Var<List<TOut>> Map<TIn, TOut>(Var<List<TIn>> list, Func<SharedLayoutBuilder, Var<TIn>, Var<TOut>> transform)
//    {
//        return serverSide != null
//            ? serverSide.Map<TIn, TOut>(
//                list,
//                (b, item) => transform(new SharedLayoutBuilder(b), item))
//            : clientSide.Map<TIn, TOut>(list, (b, item) => transform(new SharedLayoutBuilder(b), item));
//    }

//    public Var<IVNode> Optional(Var<bool> ifValue, Func<SharedLayoutBuilder, Var<IVNode>> buildControl)
//    {
//        return serverSide != null
//            ? serverSide.Optional(ifValue, b => buildControl(new SharedLayoutBuilder(b)))
//            : clientSide.Optional(ifValue, b => buildControl(new SharedLayoutBuilder(b)));
//    }

//    public Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
//    {
//        return serverSide != null ? serverSide.Tag<TTag>(tagName, setProps, children) : clientSide.Tag<TTag>(tagName, setProps, children);
//    }

//    public Var<IVNode> Tag<TTag>(string tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children)
//    {
//        return this.Tag(this.Const(tagName), setProps, children);
//    }

//    public Var<IVNode> Text(Var<string> text)
//    {
//        return serverSide != null ? serverSide.Text(text) : clientSide.Text(text);
//    }

//    public Var<bool> HasValue(Var<string> v)
//    {
//        return serverSide != null ? serverSide.HasValue(v) : clientSide.HasValue(v);
//    }

//    public Var<bool> HasObject<T>(Var<T> v)
//    {
//        return serverSide != null ? serverSide.HasObject(v) : clientSide.HasObject(v);
//    }

//    public Var<TOut> Either<TOut>(
//        Func<HtmlBuilder, Var<TOut>> serverSideOnly,
//        Func<LayoutBuilder, Var<TOut>> clientSideOnly)
//    {
//        return serverSide != null ? serverSideOnly(serverSide) : clientSideOnly(clientSide);
//    }

//    public Var<TOut> Either<TOut>(
//        Func<HtmlBuilder, TOut> serverSideOnly,
//        Func<LayoutBuilder, Var<TOut>> clientSideOnly)
//    {
//        return serverSide != null ? serverSide.Const(serverSideOnly(serverSide)) : clientSideOnly(clientSide);
//    }

//    public void Log(Var<string> value)
//    {
//        if (serverSide != null)
//        {
//            Console.WriteLine((value as ServerVar<string>).ServerSideValue);
//        }
//        else
//        {
//            clientSide.Log(value);
//        }
//    }
//}

public static class SharedLayoutBuilderExtensions
{
    public static Var<TOut> Either<TOut>(
        this ILayoutBuilder b,
        Func<ServerLayoutBuilder, Var<TOut>> serverSide,
        Func<ClientLayoutBuilder, Var<TOut>> clientSide)
    {
        if (b is ServerLayoutBuilder)
        {
            return serverSide(b as ServerLayoutBuilder);
        }
        else if (b is HtmlBuilder)
        {
            return serverSide(new ServerLayoutBuilder(b as HtmlBuilder));
        }
        else if (b is ClientLayoutBuilder)
        {
            return clientSide(b as ClientLayoutBuilder);
        }
        else if (b is LayoutBuilder)
        {
            return clientSide(new ClientLayoutBuilder(b as LayoutBuilder));
        }
        else throw new ArgumentException("Builder type is not supported");
    }

    public static void Either<TTag>(
        this IHtmlPropsBuilder<TTag> b,
        Action<AttributesBuilder<TTag>> setServerSideAttributes,
        Action<PropsBuilder<TTag>> setClientSideProperties)
    {
        var attributesBuilder = b as AttributesBuilder<TTag>;
        if (attributesBuilder != null)
        {
            if (setServerSideAttributes != null)
            {
                setServerSideAttributes(attributesBuilder);
            }
        }
        else
        {
            var propsBuilder = b as PropsBuilder<TTag>;
            if (propsBuilder != null)
            {
                if (setClientSideProperties != null)
                {
                    setClientSideProperties(propsBuilder);
                }
            }
            else throw new ArgumentException($"Properties cannot be set on type {b.GetType().Name}");
        }
    }

    public static void ClientOnly<TTag>(
        this IHtmlPropsBuilder<TTag> b,
        Action<PropsBuilder<TTag>> setClientSideProperties)
    {
        b.Either(b => { }, setClientSideProperties);
    }
}
