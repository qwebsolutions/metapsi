using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public abstract class ClientApp<TModel> : IClientApp
{
    public abstract Var<IVNode> Layout(ClientLayoutBuilder b, Var<TModel> model);

    public ClientAppDefinition GetDefinition()
    {
        return new ClientAppDefinition()
        {
            Name = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName()),
            View = (ClientLayoutBuilder b, Var<object> model) => this.Layout(b, model.As<TModel>())
        };
    }
}

public class ClientAppDefinition
{
    public string Name { get; set; }

    public Func<SyntaxBuilder, Var<HyperType.Init>> Init { get; set; }
    public Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> View { get; set; }
    public Func<SyntaxBuilder, Var<object>, Var<System.Collections.Generic.List<HyperType.Subscription>>> Subscriptions { get; }
}

public interface IClientApp
{
    ClientAppDefinition GetDefinition();
}
