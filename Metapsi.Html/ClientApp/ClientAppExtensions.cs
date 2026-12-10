using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public static class ClientAppExtensions
{
    public static Var<IVNode> Shared<TApp, TModel>(this ServerLayoutBuilder b, Var<TModel> model)
        where TApp : SharedApp<TModel>, new()
    {
        var app = new TApp();
        var sharedAppDefinition = app.GetDefinition();
        var mountNode = sharedAppDefinition.RenderMountNode(b, model.As<object>()) as ServerVar<IVNode>;
        if (mountNode == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }

        var mountNodeTag = mountNode.ServerSideValue as HtmlTag;

        if (mountNodeTag == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }

        string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
        b.HtmlBuilder.AddAttributes(
            mountNodeTag,
            b =>
            {
                b.SetId(mountNodeId);
            });

        ServerVar<TModel> serverModel = model as ServerVar<TModel>;
        if (serverModel == null)
        {
            throw new Exception($"ClientApp init model must be a server-side variable");
        }

        RequireClientAppInstance<TModel>(b, sharedAppDefinition, serverModel.ServerSideValue, (SyntaxBuilder b) => b.GetElementById(mountNodeId));
        return mountNode;
    }

    public static Var<IVNode> ClientApp<TClientApp, TModel>(this ServerLayoutBuilder b, Var<TModel> model)
        where TClientApp : ClientApp<TModel>, new()
    {
        var clientApp = new TClientApp();
        var clientAppDefinition = clientApp.GetDefinition();
        string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
        ServerVar<TModel> serverModel = model as ServerVar<TModel>;
        if (serverModel == null)
        {
            throw new Exception($"ClientApp init model must be a server-side variable");
        }

        RequireClientAppInstance(b, clientAppDefinition, serverModel.ServerSideValue, (SyntaxBuilder b) => b.GetElementById(mountNodeId));

        return b.HtmlDiv(
            b =>
            {
                b.SetId(mountNodeId);
            });
    }

    public static void RequireClientAppInstance<TModel>(
        ServerLayoutBuilder b,
        ClientAppDefinition clientAppDefinition,
        TModel initModel,
        Func<SyntaxBuilder, Var<Element>> getMountNode)
    {
        string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
        if (!b.HtmlBuilder.ResourceResolver.Repository.TryGetByDependencyId(clientAppDefinition.Name, out var module))
        {
            throw new Exception($"Client app {clientAppDefinition.Name} is not registered! Add it to the associated {nameof(WebResourceProvider)} at application startup");
        }
        var path = b.HtmlBuilder.ResourceResolver.ResolvePath(module);
        b.Require(new JsFragment(mountNodeId, b =>
        {
            b.Call(
                b =>
                {
                    var main = b.ImportName<Action<Func<Element>, TModel>>(path, "main");
                    b.Call(main, b.Def(getMountNode), b.Const(initModel));
                });
        }));
    }

    public static JsModuleFile ClientAppJsModule<TApp>()
        where TApp : IClientApp, new()
    {
        return ClientAppJsModule(new TApp());
    }

    public static JsModuleFile ClientAppJsModule(IClientApp clientApp)
    {
        var clientAppDefinition = clientApp.GetDefinition();

        var moduleName = ModuleBuilder.SanitizeName(clientApp.GetType().Assembly.GetName().Name);

        var jsModule = new JsModuleFile(moduleName, clientAppDefinition.Name);
        jsModule.Add(new JsFragment(clientAppDefinition.Name, b =>
        {
            b.AddFunction("main", (SyntaxBuilder b, Var<Func<Element>> getMountNode, Var<object> model) =>
            {
                var node = b.Call(getMountNode);

                b.Hyperapp(b.NewObj<HyperType.App<object>>(
                    b =>
                    {
                        b.Set(x => x.init, model.As<HyperType.Init>());
                        b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<object> model) =>
                        {
                            return clientAppDefinition.View(b, model);
                        }));
                        b.Set(x => x.node, node);
                        if (clientAppDefinition.Subscriptions != null)
                        {
                            b.Set(x => x.subscriptions, b.Def(clientAppDefinition.Subscriptions));
                        }
                    }));
            });
            b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = "export { main }" } });
        }));

        return jsModule;
    }
}