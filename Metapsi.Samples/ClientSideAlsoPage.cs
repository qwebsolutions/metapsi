using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public static class ClientSideAlsoPage
{
    public class Model
    {
        public string Title { get; set; } = "Client-side also page";
        public string Explainer { get; set; } = "All pages are served as HTML. Some of them, like this one, also have areas that update live in the browser, without reloading the page.";
        public string ServerSideRoute { get; set; }
        public string CustomElementRoute { get; set; }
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
        model.CustomElementRoute = await routesService.GetCustomElementPageUrl();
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
            b.Layout(b => b.Shared<SharedApp, SharedApp.Model>(b.Const(model.ClientModel))),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ServerSideRoute);
                },
                b.Text("Server-rendered sample")),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.CustomElementRoute);
                },
                b.Text("Custom element sample")));
    }

    //public static Var<IVNode> ClientSide<TModel>(
    //    this ServerLayoutBuilder b,
    //    TModel model,
    //    Func<ILayoutBuilder, Var<TModel>, Var<IVNode>> view,
    //    params Func<SyntaxBuilder, Var<TModel>, Var<HyperType.Subscription>>[] subscriptions)
    //{
    //    var serverNode = view(b, b.Const(model));
    //    ServerVar<IVNode> serverNodeVar = serverNode as ServerVar<IVNode>;
    //    if (serverNodeVar == null)
    //    {
    //        throw new Exception("Shared layouts must return a root tag node");
    //    }
    //    var tag = serverNodeVar.ServerSideValue as HtmlTag;
    //    string mountNodeId = HyperappCounterNode.GetCounterId(b.HtmlBuilder);
    //    b.HtmlBuilder.AddAttributes(
    //        tag,
    //        b =>
    //        {
    //            b.SetId(mountNodeId);
    //        });

    //    b.HtmlBuilder.Require(new JsFragment(mountNodeId, b =>
    //    {
    //        b.Call(b =>
    //        {
    //            var node = b.GetElementById(mountNodeId);

    //            b.Hyperapp(b.NewObj<HyperType.App<TModel>>(
    //                b =>
    //                {
    //                    b.Set(x => x.init, b.Const(model).As<HyperType.Init>());
    //                    b.Set(x => x.view, b.Def((ClientLayoutBuilder b, Var<TModel> model) =>
    //                    {
    //                        return view(b, model);
    //                    }));
    //                    b.Set(x => x.node, node);
    //                    // TODO: Subscriptions not implemented
    //                }));
    //        });
    //    }));

    //    return serverNode;
    //}
}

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
