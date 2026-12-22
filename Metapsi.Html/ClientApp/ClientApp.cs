using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Collections.Generic;

namespace Metapsi;

public abstract class ClientApp<TModel> : IClientApp
{
    public ClientApp()
    {
        this.AppName = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName());
        var package = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
        var file = new JsModuleFile(package, this.AppName);
        this.Package = file.Package;
        this.FileName = file.FileName;
    }

    public string Package { get; }
    public string AppName { get; }
    public string FileName { get; }

    Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> IClientApp.View => (b, model) => this.Layout(b, model.As<TModel>());

    public ResourceContent GetContent(IResourcePathResolver resourcePathResolver, IJsonSerializer serializer, IHasher hasher, ResourceBuilderOptions options)
    {
        var mainFnName = this.GetMainFunctionFragmentId();
        JsModuleFile moduleFile = new JsModuleFile(this.Package, this.FileName)
            .Add(b =>
            {
                b.AddFunction(mainFnName, ClientAppExtensions.GetMainFunction(this));
                b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = $"export {{ {mainFnName} }}" } });
                return new JsFragment(mainFnName, b.Module, b.RequiredDependencies);
            });

        return moduleFile.GetContent(resourcePathResolver, serializer, hasher, options);
    }

    public abstract Var<IVNode> Layout(ClientLayoutBuilder b, Var<TModel> model);
}

public interface IClientApp : IResourceContent
{
    public string Package { get; }
    public string AppName { get; }

    Func<ClientLayoutBuilder,Var<object>, Var<IVNode>> View { get; }
}

public class ClientAppInstance<TModel> : IDependency
{
    private readonly IClientApp clientApp;
    private readonly TModel dataModel;
    private readonly string mountNodeId;

    public ClientAppInstance(IClientApp clientApp, TModel dataModel, string mountNodeId)
    {
        this.DependencyId = $"client-app-{clientApp.Package}-{clientApp.AppName}-{mountNodeId}";
        this.clientApp = clientApp;
        this.dataModel = dataModel;
        this.mountNodeId = mountNodeId;
    }

    public string DependencyId { get; }

    public DependencyImport GetImport(HtmlBuilder b, IDependencyResolver dependencyResolver)
    {
        var import = b.ResolvePath(new ResourceIdentifier(clientApp.Package, ResourceIdentifier.DynamicVersion, clientApp.FileName));
        var mainFnName = $"run_{clientApp.AppName}";

        ModuleBuilder moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);

        if (!string.IsNullOrEmpty(import))
        {
            var resource = dependencyResolver.GetResolvingResource(b.ResourcePathResolver, this.clientApp.GetMainFunctionFragmentId());
            moduleBuilder.RequireAll(resource);

            moduleBuilder.Call(
                b =>
                {
                    var main = b.ImportName<Action<TModel, Func<Element>>>(import, mainFnName);
                    b.Call(main, b.Const(this.dataModel), b.Def((SyntaxBuilder b) => b.GetElementById(mountNodeId)));
                });
        }
        else
        {
            var mainFn = moduleBuilder.AddFunction(mainFnName, ClientAppExtensions.GetMainFunction(this.clientApp));
            moduleBuilder.Call(
                b =>
                {
                    b.Call(mainFn, b.Const(this.dataModel).As<object>(), b.Def((SyntaxBuilder b) => b.GetElementById(mountNodeId)));
                });
        }
        var importTag = b.Tag(
            "script",
            b =>
            {
                b.SetAttribute("type", "module");
            },
            new JsModuleNode()
            {
                Module = moduleBuilder.Module
            });

        return new DependencyImport(
            importTag,
            moduleBuilder.RequiredDependencies,
            new List<IDependency>() { this });
    }
}