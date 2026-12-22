using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public interface ISharedApp : IClientApp
{
    Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode { get; }
}

public abstract class SharedApp<TModel> : ISharedApp
{
    public Func<ServerLayoutBuilder, Var<object>, Var<IVNode>> RenderMountNode => (ServerLayoutBuilder b, Var<object> model) => Layout(b, model.As<TModel>());


    public SharedApp()
    {
        this.AppName = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName());
        this.Package = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
        var jsModuleFile = new JsModuleFile(this.Package, this.AppName);
        this.FileName = jsModuleFile.FileName;
    }

    public string Package { get; }
    public string AppName { get; }
    public string FileName { get; }


    Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> IClientApp.View => (b, model) => this.Layout(b, model.As<TModel>());

    public ResourceIdentifier ResourceIdentifier { get; }

    public abstract Var<IVNode> Layout(ILayoutBuilder b, Var<TModel> model);

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var mainFnName = $"run_{this.AppName}";
        JsModuleFile moduleFile = new JsModuleFile(this.Package, this.AppName)
            .Add(b =>
            {
                b.AddFunction(mainFnName, ClientAppExtensions.GetMainFunction(this));
                b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = $"export {{ {mainFnName} }}" } });
                return new JsFragment(mainFnName, b.Module, b.RequiredDependencies);
            });

        return moduleFile.GetContent(resourcePathResolver, serializer, hasher, options);
    }
}
