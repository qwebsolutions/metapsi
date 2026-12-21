using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Linq;
using static Metapsi.Hyperapp.HyperType;

namespace Metapsi;

public static partial class ClientAppExtensions
{
    public static Var<IVNode> Shared<TApp, TModel>(this ServerLayoutBuilder b, Var<TModel> model)
        where TApp : SharedApp<TModel>, new()
    {
        var app = new TApp();
        var mountNode = app.RenderMountNode(b, model.As<object>()) as ServerVar<IVNode>;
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
        b.Require(new ClientAppInstance<TModel>(app, serverModel.ServerSideValue, mountNodeId));

        return mountNode;
    }

    public static Var<IVNode> ClientApp<TClientApp, TModel>(this ServerLayoutBuilder b, Var<TModel> model)
        where TClientApp : ClientApp<TModel>, new()
    {
        var clientApp = new TClientApp();
        string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
        ServerVar<TModel> serverModel = model as ServerVar<TModel>;
        if (serverModel == null)
        {
            throw new Exception($"ClientApp init model must be a server-side variable");
        }

        b.Require(new ClientAppInstance<TModel>(clientApp, serverModel.ServerSideValue, mountNodeId));

        return b.HtmlDiv(
            b =>
            {
                b.SetId(mountNodeId);
            });
    }

    //public static string GetAppName(IClientApp clientApp)
    //{
    //    var appName = ModuleBuilder.SanitizeName(clientApp.GetType().CSharpTypeName());
    //    return appName;
    //}

    public static Action<SyntaxBuilder, Var<object>, Var<Func<Element>>> GetMainFunction(
        IClientApp clientApp)
    {
        return (SyntaxBuilder b, Var<object> model, Var<Func<Element>> getMountNode) =>
        {
            var node = b.Call(getMountNode);
            //b.Log("running" + mainFnName);
            b.Log("model", model);
            b.Log("mountNode", node);
            b.Hyperapp(b.NewObj<HyperType.App<object>>(
                b =>
                {
                    b.Set(x => x.init, model.As<HyperType.Init>());
                    b.Set(x => x.view, b.Def(clientApp.View));
                    b.Set(x => x.node, node);
                    //if (subscriptions != null)
                    //{
                    //    b.Set(x => x.subscriptions, b.Def(subscriptions));
                    //}
                }));
        };
    }

    //public static JsModuleFile GetModule(this IClientApp clientApp)
    //{
    //    var mainFnName = $"run_{GetAppName(clientApp)}";
    //    var mainFn = GetMainFunction(clientApp);
    //    return new JsModuleFile(
    //        clientApp.ResourceIdentifier.Package,
    //        clientApp.ResourceIdentifier.FileName)
    //        .Add(new JsFragment(
    //            mainFnName,
    //            b =>
    //            {
    //                b.AddFunction(mainFnName, GetMainFunction(clientApp));
    //            }))
    //        .Add(new JsFragment(
    //            "export_main",
    //            b =>
    //            {
    //                b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = $"export {{ {mainFnName} }}" } });
    //            }));
    //}

    //public static void RequireClientAppInstance<TModel>(
    //    ServerLayoutBuilder b,
    //    IClientApp clientApp,
    //    TModel initModel,
    //    string mountNodeId)
    ////{
    ////    var import = b.HtmlBuilder.ResolvePath(clientApp.ResourceIdentifier);
    ////    var mainFnName = $"run_{GetAppName(clientApp)}";
    ////    if (!string.IsNullOrEmpty(import))
    ////    {
    ////        var module = clientApp.GetModule();
    ////        b.RequireAll(GetModule(clientApp));
    ////        b.Require(
    ////            new JsFragment($"render-registered-{mountNodeId}",
    ////            b =>
    ////            {

    ////                b.Call(
    ////                    b =>
    ////                    {
    ////                        var main = b.ImportName<Action<TModel, Func<Element>>>(import, mainFnName);
    ////                        b.Call(main, b.Const(initModel), b.Def((SyntaxBuilder b) => b.GetElementById(mountNodeId)));
    ////                    });
    ////            }));
    ////    }
    ////    else
    ////    {
    ////        b.Require(new JsFragment(
    ////            $"inline-{mountNodeId}",
    ////            b =>
    ////            {
    ////                var mainFn = b.AddFunction(mainFnName, GetMainFunction(clientApp));
    ////                //jsModuleFile.Fragments.Single().Builder(b);
    ////                //var model = b.Const(initModel);
    ////                //b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = mainFnName } });
    ////                b.Call(
    ////                    b =>
    ////                    {
    ////                        //var main = b.ImportName<Action<TModel, Func<Element>>>(import, mainFnName);
    ////                        b.Call(mainFn, b.Const(initModel).As<object>(), b.Def((SyntaxBuilder b) => b.GetElementById(mountNodeId)));
    ////                    });
    ////            }));
    ////    }

    //}

    //public static JsModuleFile ClientAppJsModule<TApp>()
    //    where TApp : IClientApp, new()
    //{
    //    return new TApp().GetModule();
    //}

    //public static JsModuleFile ClientAppJsModule(IClientApp clientApp)
    //{
    //    var clientAppDefinition = clientApp.GetDefinition();

    //    var moduleName = ModuleBuilder.SanitizeName(clientApp.GetType().Assembly.GetName().Name);

    //    var jsModule = new JsModuleFile(moduleName, clientAppDefinition.Name);
    //    jsModule.Add(new JsFragment(clientAppDefinition.Name, b =>
    //    {
    //        b.AddFunction("main", (SyntaxBuilder b, Var<Func<Element>> getMountNode, Var<object> model) =>
    //        {
    //            var node = b.Call(getMountNode);

    //            b.Hyperapp(b.NewObj<HyperType.App<object>>(
    //                b =>
    //                {
    //                    b.Set(x => x.init, model.As<HyperType.Init>());
    //                    b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<object> model) =>
    //                    {
    //                        return clientAppDefinition.View(b, model);
    //                    }));
    //                    b.Set(x => x.node, node);
    //                    if (clientAppDefinition.Subscriptions != null)
    //                    {
    //                        b.Set(x => x.subscriptions, b.Def(clientAppDefinition.Subscriptions));
    //                    }
    //                }));
    //        });
    //        b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = "export { main }" } });
    //    }));

    //    return jsModule;
    //}
}