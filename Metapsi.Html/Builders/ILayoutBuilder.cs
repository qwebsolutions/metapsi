using Metapsi.Syntax;
using System;
using System.Collections.Generic;

namespace Metapsi.Html;

public interface IVNode { }

public interface ILayoutBuilder : ITransformationsBuilder<ILayoutBuilder>, ICanRequireDependency
{
    Var<IVNode> Tag<TTag>(Var<string> tagName, Action<IHtmlPropsBuilder<TTag>> setProps, Var<List<IVNode>> children);
    Var<IVNode> Text(Var<string> text);

    Var<IVNode> Optional(Var<bool> ifValue, System.Func<ILayoutBuilder, Var<IVNode>> buildControl);
    Var<List<TOut>> Map<TIn, TOut>(
        Var<List<TIn>> list,
        Func<ILayoutBuilder, Var<TIn>, Var<TOut>> transform);
}
