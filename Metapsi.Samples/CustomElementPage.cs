using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public static class CustomElementPage
{
    public class Model
    {
        public Model(string clientSideRoute, string serverSideRoute, string loadMessagesApi)
        {
            ClientSideRoute = clientSideRoute;
            ServerSideRoute = serverSideRoute;
            LoadMessagesApi = loadMessagesApi;
        }

        public string ClientSideRoute { get; set; }
        public string ServerSideRoute { get; set; }
        public string LoadMessagesApi { get; set; }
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

        var model = new Model(
            await routesService.GetClientPageUrl(),
            await routesService.GetServerPageUrl(),
            await routesService.GetLoadMessagesApi());

        return model;
    }

    public static async Task<List<SharedApp.Message>> LoadMessages(
        IUserService userService,
        IMessagesRepository messagesRepository)
    {
        var user = await userService.GetUser();
        var messages = await messagesRepository.LoadMessages(user.UserId);

        var displayMessages = SharedAppExtensions.ToDisplayMessages(messages, userId =>
        {
            if (userId != user.UserId)
            {
                throw new System.Exception("Invalid user id");
            }
            return user.UserName;
        });

        return displayMessages;
    }

    public static void ContainsCustomElement(HtmlBuilder b, Model model)
    {
        var ce = b.RequireCustomElement<LiveMessagesControl>();
        b.BodyAppend(b.Tag(ce.Tag, b =>
        {
            b.SetAttribute(LiveMessagesControl.GetMessagesApiAttribute, model.LoadMessagesApi);
        }));
        b.BodyAppend(
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ClientSideRoute);
                },
                b.Text("Shared layout sample")),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ServerSideRoute);
                },
                b.Text("Server-rendered sample")));
    }
}

public class LiveMessagesControl : CustomElement<LiveMessagesControl.Model>
{
    public const string GetMessagesApiAttribute = "get-messages-api";

    public override Var<HyperType.StateWithEffects> OnInit(SyntaxBuilder b, Var<Element> element)
    {
        var getMessagesApi = b.GetAttribute<string>(element, b.Const(GetMessagesApiAttribute));
        return b.MakeStateWithEffects(
            b.NewObj<Model>(
                b =>
                {
                    b.Set(x => x.IsLoading, true);
                    b.Set(x => x.GetMessagesApi, getMessagesApi);
                }),
            LoadMessagesEffect(b));
    }

    private Var<HyperType.Effect> LoadMessagesEffect(SyntaxBuilder b)
    {
        return b.MakeEffect(
            (b, dispatch) =>
            {
                b.Dispatch(dispatch, b.MakeAction((SyntaxBuilder b, Var<Model> model) =>
                {
                    b.Set(model, x => x.IsLoading, true);
                    return b.MakeStateWithEffects(
                        model,
                        b.GetJsonEffect<Model, List<SharedApp.Message>>(
                            b.Get(model, x => x.GetMessagesApi),
                            b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<List<SharedApp.Message>> messages) =>
                            {
                                b.Set(model, x => x.Messages, messages);
                                b.Set(model, x => x.IsLoading, false);
                                return b.Clone(model);
                            }),
                            b.MakeAction((SyntaxBuilder b, Var<Model> model, Var<Html.Error> error) =>
                            {
                                b.Set(model, x => x.IsLoading, false);
                                return b.Clone(model);
                            })));
                }));
            });
    }

    public override IRootControl OnRender(ClientLayoutBuilder b, Var<Model> model)
    {
        b.Require(Stylesheet.DefaultText());
        return this.Root(
            b.If(
                b.Get(model, x => x.IsLoading),
                b => b.Text("..."),
                b => b.MessageList(
                    b.Get(model, x => x.Messages),
                    "You have no messages")));
    }

    public class Model
    {
        public bool IsLoading { get; set; }
        public string GetMessagesApi { get; set; }
        public List<SharedApp.Message> Messages { get; set; } = new List<SharedApp.Message>();
    }
}
