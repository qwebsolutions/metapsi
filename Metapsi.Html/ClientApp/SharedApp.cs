using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public interface ISharedApp : IClientApp
{
    Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode { get; }
}

public abstract class SharedApp<TModel> : ISharedApp, IClientApp
{
    public Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode => (ServerLayoutBuilder b, Var<object> model) => Layout(b, model.As<TModel>());

    public SharedApp()
    {
        var packageName = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
        var appName = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName());
        var reuseFileConvensions = new JsModuleFile(packageName, appName);
        this.ResourceIdentifier = new ResourceIdentifier(reuseFileConvensions.Package, ResourceIdentifier.DynamicVersion, reuseFileConvensions.FileName);
    }

    Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> IClientApp.View => (b, model) => this.Layout(b, model.As<TModel>());

    public ResourceIdentifier ResourceIdentifier { get; }

    public abstract Var<IVNode> Layout(ILayoutBuilder b, Var<TModel> model);
}
