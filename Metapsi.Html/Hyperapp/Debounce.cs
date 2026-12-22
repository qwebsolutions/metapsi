using Metapsi.Syntax;
using System;

namespace Metapsi.Hyperapp
{
    public static class Effect
    {
        public static readonly ResourceIdentifier DebounceJs = EmbeddedResource.Identifier(typeof(HyperType.Effect).Assembly, ResourceIdentifier.DynamicVersion, "Debounce.js");

        public static Var<HyperType.Effect> Debounce<TState>(
            this SyntaxBuilder b,
            Var<int> delayMs,
            Var<HyperType.Action<TState>> action)
        {
            var debounceProps = b.NewObj<object>();
            b.SetProperty(debounceProps, b.Const("wait"), delayMs);
            b.SetProperty(debounceProps, b.Const("action"), action);
            var resource = b.ResolvePath(DebounceJs);
            var debounce = b.ImportName<Func<object, HyperType.Effect>>(resource, "Debounce");
            return b.Call(debounce, debounceProps);
        }
    }
}
