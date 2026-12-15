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
        return new ClientAppDefinition(
            ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName()),
            (ClientLayoutBuilder b, Var<object> model) => this.Layout(b, model.As<TModel>()));
    }
}

public class ClientAppDefinition : JsFragment
{
    public ClientAppDefinition(
        string appName,
        Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> view,
        Func<SyntaxBuilder, Var<object>, Var<System.Collections.Generic.List<HyperType.Subscription>>> subscriptions = null) : base(
            appName,
            b =>
            {
                b.AddFunction(
                    $"run_{ModuleBuilder.SanitizeName(appName)}",
                    (SyntaxBuilder b, Var<object> model, Var<string> mountNodeId) =>
                    {
                        var node = b.Call((SyntaxBuilder b) => b.GetElementById(mountNodeId));

                        b.Hyperapp(b.NewObj<HyperType.App<object>>(
                            b =>
                            {
                                b.Set(x => x.init, model.As<HyperType.Init>());
                                b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<object> model) =>
                                {
                                    return view(b, model);
                                }));
                                b.Set(x => x.node, node);
                                if (subscriptions != null)
                                {
                                    b.Set(x => x.subscriptions, b.Def(subscriptions));
                                }
                            }));
                    });
                
            })
    {
        this.Name = appName;
        //this.Init = init;
        this.View = view;
        this.Subscriptions = subscriptions;
    }

    public string Name { get; set; }

    //public Func<SyntaxBuilder, Var<HyperType.Init>> Init { get; set; }
    public Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> View { get; set; }
    public Func<SyntaxBuilder, Var<object>, Var<System.Collections.Generic.List<HyperType.Subscription>>> Subscriptions { get; }
}

public interface IClientApp
{
    ClientAppDefinition GetDefinition();
}
