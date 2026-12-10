using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public class SharedAppDefinition : ClientAppDefinition
{
    public Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode { get; set; }
}


public interface ISharedApp
{
    SharedAppDefinition GetDefinition();
}

public abstract class SharedApp<TModel> : ISharedApp, IClientApp
{
    public abstract Var<IVNode> Layout(ILayoutBuilder b, Var<TModel> model);

    public SharedAppDefinition GetDefinition()
    {
        return new SharedAppDefinition()
        {
            RenderMountNode = (ServerLayoutBuilder b, Var<object> model) => Layout(b, model.As<TModel>()),
            Name = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName()),
            View = (ClientLayoutBuilder b, Var<object> model) => this.Layout(b, model.As<TModel>())
        };
    }

    ClientAppDefinition IClientApp.GetDefinition()
    {
        return this.GetDefinition();
    }
}
