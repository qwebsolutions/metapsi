using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

//public class SharedAppDefinition : ClientAppDefinition
//{
    
//}


public interface ISharedApp : IClientApp
{
    Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode { get; }
}

public abstract class SharedApp<TModel> : ISharedApp, IClientApp
{
    public Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode => (ServerLayoutBuilder b, Var<object> model) => Layout(b, model.As<TModel>());

    public abstract Var<IVNode> Layout(ILayoutBuilder b, Var<TModel> model);

    public ClientAppDefinition GetDefinition()
    {
        return new ClientAppDefinition(
            ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName()),
            (ClientLayoutBuilder b, Var<object> model) => this.Layout(b, model.As<TModel>()));
    }
}
