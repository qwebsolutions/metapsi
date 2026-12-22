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

    public static string GetMainFunctionFragmentId(this IClientApp clientApp)
    {
        return $"run_{clientApp.AppName}";
    }
}