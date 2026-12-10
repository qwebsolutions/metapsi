using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Metapsi.Samples;

public static class ClientSideAlsoPage
{
    public class Model
    {
        public string Title { get; set; } = "Client-side also page";
        public string Explainer { get; set; } = "All pages are served as HTML. Some of them, like this one, also have areas that update live in the browser, without reloading the page.";
        public string ServerSideRoute { get; set; }
        public SharedApp.Model ClientModel { get; set; } = new SharedApp.Model(); // <- It's a good practice to initialze all properties, it reduces undefined references client-side
    }

    public static async Task<Model> LoadModel(
        IUserService userService,
        IMessagesRepository messagesRepository,
        IRoutesService routesService)
    {
        var user = await userService.GetUser();
        if (user == null)
        {
            throw new System.Exception("No user");
        }

        var messages = await messagesRepository.LoadMessages(user.UserId);

        var model = new Model();
        model.ServerSideRoute = await routesService.GetServerPageUrl();
        model.ClientModel.PostUrl = await routesService.GetPostMessageApiUrl();
        model.ClientModel.Messages = SharedAppExtensions.ToDisplayMessages(messages, userId =>
        {
            if (userId != user.UserId)
            {
                throw new System.Exception("Invalid user id");
            }
            return user.UserName;
        });
        return model;
    }

    public static void ClientSideAlso(HtmlBuilder b, Model model)
    {
        b.Require(Stylesheet.DefaultText);
        b.HeadAppend(b.HtmlTitle(model.Title));
        b.BodyAppend(
            b.HtmlDiv(
                b =>
                {
                    b.AddClass(Stylesheet.PageNote);
                },
                b.HtmlSpan(
                    b =>
                    {
                        b.AddClass(Stylesheet.Explainer);
                    },
                    b.Text(model.Explainer))),
            //(ClientSideOnlyArea.SharedView(
            //    new SharedLayoutBuilder(b),
            //    new ServerVar<ClientSideOnlyArea.Model>(model.ClientModel)) as ServerVar<IVNode>).ServerSideValue as IHtmlNode,
            //    (HtmlBuilder b, Var<ClientSideOnlyArea.Message> message) => string.Empty) as ServerVar<IVNode>).ServerSideValue as IHtmlNode,
            //(ClientSideOnlyArea.ClientSideViewSS(b, new ServerVar<ClientSideOnlyArea.Model>(model.ClientModel)) as ServerVar<IVNode>).ServerSideValue as IHtmlNode,
            b.Layout(b => b.Shared<SharedApp, SharedApp.Model>(b.Const(model.ClientModel))),
            //b.Layout(b => b.ClientApp<TestClientApp, TestClientApp.Model>(b.Const(new TestClientApp.Model()))),
            //b.Layout(
            //    b=> b.ClientSide(
            //        model.ClientModel,
            //        ClientSideOnlyArea.SharedView)),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ServerSideRoute);
                },
                b.Text("Go to server-rendered sample")));
    }

    public static Var<IVNode> ClientSide<TModel>(
        this ServerLayoutBuilder b,
        TModel model,
        Func<ILayoutBuilder, Var<TModel>, Var<IVNode>> view,
        params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    {
        var serverNode = view(b, b.Const(model));
        ServerVar<IVNode> serverNodeVar = serverNode as ServerVar<IVNode>;
        if (serverNodeVar == null)
        {
            throw new Exception("Shared layouts must return a root tag node");
        }
        var tag = serverNodeVar.ServerSideValue as HtmlTag;
        string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
        b.HtmlBuilder.AddAttributes(
            tag,
            b =>
            {
                b.SetId(mountNodeId);
            });

        b.HtmlBuilder.Require(new JsFragment(mountNodeId, b =>
        {
            b.Call(b =>
            {
                var node = b.GetElementById(mountNodeId);

                b.Hyperapp(b.NewObj<HyperType.App<TModel>>(
                    b =>
                    {
                        b.Set(x => x.init, b.Const(model).As<HyperType.Init>());
                        b.Set(x => x.view, b.Def((LayoutBuilder b, Var<TModel> model) =>
                        {
                            return view(b, model);
                        }));
                        b.Set(x => x.node, node);
                        // TODO: Subscriptions not implemented
                    }));
            });
        }));

        return serverNode;
        //return Hyperapp(
        //    b, 
        //    model,view, subscriptions);
    }
}


//public class TestSharedApp : SharedApp<ClientSideOnlyArea.Model>
//{
//    public override Var<IVNode> Layout(ILayoutBuilder b, Var<ClientSideOnlyArea.Model> model)
//    {
//        return ClientSideOnlyArea.SharedView(b, model);
//        //return b.HtmlDiv(
//        //    b.HtmlTextarea(
//        //        b =>
//        //        {
//        //            b.Either(
//        //                b =>
//        //                {
//        //                    b.SetAttribute("value", b.Get(model, x => x.Text));
//        //                },
//        //                b =>
//        //                {
//        //                    b.BindTo(model, x => x.Text);
//        //                });
//        //        }),
//        //    b.Text(b.Get(model, x => x.Text)));
//    }

//    public class Model
//    {
//        public string Text { get; set; } = "Server set";
//    }
//}

public class TestClientApp : ClientApp<TestClientApp.Model>
{
    public override Var<IVNode> Layout(ClientLayoutBuilder b, Var<Model> model)
    {
        return b.HtmlDiv(
            b.HtmlTextarea(
                b =>
                {
                    b.Either(
                        b =>
                        {
                            b.SetAttribute("value", b.Get(model, x => x.Text));
                        },
                        b =>
                        {
                            b.BindTo(model, x => x.Text);
                        });
                }),
            b.Text(b.Get(model, x => x.Text)));
    }

    public class Model
    {
        public string Text { get; set; } = "Server set";
    }
}
