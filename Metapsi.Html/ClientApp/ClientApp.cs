using Metapsi.Html;
using System;

namespace Metapsi;

public abstract class ClientApp<TModel> : IClientApp
{
    public ClientApp()
    {
        var packageName = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
        var appName = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName());
        var reuseFileConvensions = new JsModuleFile(packageName, appName);
        this.ResourceIdentifier = new ResourceIdentifier(reuseFileConvensions.Package, ResourceIdentifier.DynamicVersion, reuseFileConvensions.FileName);
    }

    Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> IClientApp.View => (b, model) => this.Layout(b, model.As<TModel>());

    public ResourceIdentifier ResourceIdentifier { get; }

    public abstract Var<IVNode> Layout(ClientLayoutBuilder b, Var<TModel> model);
}

public interface IClientApp
{
    Func<ClientLayoutBuilder,Var<object>, Var<IVNode>> View { get; }
    ResourceIdentifier ResourceIdentifier { get; }
}
