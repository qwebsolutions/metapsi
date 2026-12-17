using Metapsi.Syntax;
using System;
using System.Collections.Generic;

namespace Metapsi.Html;

public interface IVNode { }

/// <summary>
/// Supports templating-like syntax.
/// </summary>
/// <remarks>Var&lt;string&gt; and string variants coexist for practical reasons, so the implementation can base the indirect call on the direct one. 
/// These are oposites based on the runtime environment (server or browser) </remarks>
public interface ILayoutBuilder : ITransformationsBuilder<ILayoutBuilder>, ICanRequireDependency
{
    Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children);
    Var<IVNode> Tag<TTag>(string tagName, Action<IAttributesBuilder<TTag>> setProps, Var<List<IVNode>> children);

    Var<IVNode> Text(Var<string> text);
    Var<IVNode> Text(string text);

    Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl);
    Var<List<TOut>> Map<TIn, TOut>(
        Var<List<TIn>> list,
        Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform);
}

public static class ILayoutBuilderExtensions
{
    // 3 parameters - Var<string> tag, setProps, Var<List<IVNode>> is the default in ILayoutBuilder

    public static Var<IVNode> Tag<TTag>(this ILayoutBuilder b, Var<string> tagName, Action<IAttributesBuilder<TTag>> setProps, params Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag<TTag>(tagName, setProps, b.List(children));
    }

    public static Var<IVNode> Tag<TTag>(this ILayoutBuilder b, string tagName, Action<IAttributesBuilder<TTag>> setProps, params Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag<TTag>(tagName, setProps, b.List(children));
    }

    // 2 parameters -> only make sense on ILayoutBuilder, the other builders exist just to have a type on attributes

    public static Var<IVNode> Tag(this ILayoutBuilder b, Var<string> tagName, Var<List<IVNode>> children)
    {
        return b.Tag<object>(tagName, b => { }, children);
    }

    public static Var<IVNode> Tag(this ILayoutBuilder b, string tagName, Var<List<IVNode>> children)
    {
        return b.Tag<object>(tagName, b => { }, children);
    }

    public static Var<IVNode> Tag(this ILayoutBuilder b, Var<string> tagName, params Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag<object>(tagName, b => { }, b.List(children));
    }

    public static Var<IVNode> Tag(this ILayoutBuilder b, string tagName, params Var<Metapsi.Html.IVNode>[] children)
    {
        return b.Tag<object>(tagName, b => { }, b.List(children));
    }
}