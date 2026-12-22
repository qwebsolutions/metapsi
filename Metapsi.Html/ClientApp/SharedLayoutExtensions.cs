using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;

namespace Metapsi;

public static class SharedLayoutExtensions
{
    public static Var<IVNode> Shared<TModel>(this ServerLayoutBuilder b, Var<TModel> initModel, Func<ILayoutBuilder, Var<TModel>, Var<IVNode>> shared)
    {
        var mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);

        ServerVar<TModel> serverModel = initModel as ServerVar<TModel>;
        if (serverModel == null)
        {
            throw new Exception($"Shared init model must be a server-side variable");
        }

        var moduleBuilder = new ModuleBuilder(b.ResourcePathResolver, b.Hasher);
        moduleBuilder.Call(
            b =>
            {
                var clientSideMountNode = b.GetElementById(mountNodeId);
                b.Hyperapp<TModel>(b.SetProps<HyperType.App<TModel>>(b.NewObj(),
                    b =>
                    {
                        b.Set(x => x.node, clientSideMountNode);
                        b.Set(x => x.init, b.Const(serverModel.ServerSideValue).As<HyperType.Init>());
                        b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<TModel> model) => shared(b, model)));
                    }));
            });

        b.Require(new JsFragment($"client-app-{mountNodeId}", moduleBuilder.Module, moduleBuilder.RequiredDependencies));
        var mountNodeVar = shared(b, initModel);
        var mountNode = mountNodeVar as ServerVar<IVNode>;
        if (mountNode == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }

        var mountNodeTag = mountNode.ServerSideValue as HtmlTag;

        if (mountNodeTag == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }
        b.HtmlBuilder.AddAttributes(mountNodeTag, b =>
        {
            b.SetId(mountNodeId);
        });

        return mountNode;
    }
}