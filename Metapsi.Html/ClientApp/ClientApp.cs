using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using static Metapsi.Hyperapp.HyperType;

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



    //public JsModuleFile GetDefinition()
    //{
    //    return new ClientAppDefinition(
    //        ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name),
    //        ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName()),
    //        (ClientLayoutBuilder b, Var<object> model) => this.Layout(b, model.As<TModel>()));
    //}

    //public JsModuleFile GetModule()
    //{
    //    var packageName = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
        

    //    return ClientAppExtensions.GetClientAppModuleFile(
    //        packageName,
    //        appName,
    //        (ClientLayoutBuilder b, Var<object> model) =>
    //        {
    //            return this.Layout(b, model.As<TModel>());
    //        });
    //}

    //public ClientAppDefinition GetDefinition()
    //{
    //    var packageName = ModuleBuilder.SanitizeName(this.GetType().Assembly.GetName().Name);
    //    var appName = ModuleBuilder.SanitizeName(this.GetType().CSharpTypeName());
    //    return ClientAppExtensions.GetClientAppDefinition(
    //        packageName,
    //        appName,
    //        (ClientLayoutBuilder b, Var<object> model) => Layout(b, model.As<TModel>()));
    //}
}

//public class ClientAppDefinition
//{
//    public ClientAppDefinition(
//        string packageName,
//        string appName,
//        Action<SyntaxBuilder, Var<object>, Var<Func<Element>>> mainFn)
//    {
//        this.PackageName = packageName;
//        AppName = appName;
//        MainFn = mainFn;
//    }

//    public string PackageName { get; }
//    public string AppName { get; }
//    public System.Action<SyntaxBuilder, Var<object>, Var<Func<Element>>> MainFn { get; }
//}

public static partial class ClientAppExtensions
{


    //public static ClientAppDefinition GetClientAppDefinition(
    //    string packageName,
    //    string appName,
    //    System.Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> view)
    //{
    //    return new ClientAppDefinition(
    //        packageName,
    //        appName,
    //        (SyntaxBuilder b, Var<object> model, Var<Func<Element>> getMountNode) =>
    //        {
    //            var node = b.Call(getMountNode);
    //            //b.Log("running" + mainFnName);
    //            b.Log("model", model);
    //            b.Log("mountNode", node);
    //            b.Hyperapp(b.NewObj<HyperType.App<object>>(
    //                b =>
    //                {
    //                    b.Set(x => x.init, model.As<HyperType.Init>());
    //                    b.Set(x => x.view, b.Def(view));
    //                    b.Set(x => x.node, node);
    //                    //if (subscriptions != null)
    //                    //{
    //                    //    b.Set(x => x.subscriptions, b.Def(subscriptions));
    //                    //}
    //                }));
    //        });
    //}

    //public static JsModuleFile GetClientAppModuleFile(
    //    string packageName,
    //    string appName,
    //    Func<ClientLayoutBuilder, Var<object>, Var<IVNode>> view)
    //{
    //    var mainFnName = $"run_{appName}";

    //    var module = new JsModuleFile(packageName, appName)
    //        .Add(
    //        new JsFragment(mainFnName,
    //        b =>
    //        {
    //            b.AddFunction(
    //                mainFnName,
    //                (SyntaxBuilder b, Var<object> model, Var<Func<Element>> getMountNode) =>
    //                {
    //                    var node = b.Call(getMountNode);
    //                    b.Log("running" + mainFnName);
    //                    b.Log("model", model);
    //                    b.Log("mountNode", node);
    //                    b.Hyperapp(b.NewObj<HyperType.App<object>>(
    //                        b =>
    //                        {
    //                            b.Set(x => x.init, model.As<HyperType.Init>());
    //                            b.Set(x => x.view, b.Def(view));
    //                            b.Set(x => x.node, node);
    //                            //if (subscriptions != null)
    //                            //{
    //                            //    b.Set(x => x.subscriptions, b.Def(subscriptions));
    //                            //}
    //                        }));
    //                });
    //            b.Module.Nodes.Add(new SyntaxNode() { Identifier = new IdentifierNode() { Name = $"export {{ {mainFnName} }}" } });
    //        }));

    //    return module;
    //}
}

public interface IClientApp
{
    Func<ClientLayoutBuilder,Var<object>, Var<IVNode>> View { get; }
    ResourceIdentifier ResourceIdentifier { get; }
    //Action<SyntaxBuilder, Var<object>, Var<Func<Element>>> Main { get; }
    //JsModuleFile GetModule();
    //ClientAppDefinition GetDefinition();
}
