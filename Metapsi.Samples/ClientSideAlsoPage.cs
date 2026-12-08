using Metapsi.Html;
using Metapsi.Hyperapp;
using Metapsi.Syntax;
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
        public ClientSideOnlyArea.Model ClientModel { get; set; } = new ClientSideOnlyArea.Model(); // <- It's a good practice to initialze all properties, it reduces undefined references client-side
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
        model.ClientModel.Messages = ClientSideOnlyArea.ToDisplayMessages(messages, userId =>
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
            
            b.ClientSide(
                model.ClientModel,
                ClientSideOnlyArea.SharedView),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ServerSideRoute);
                },
                b.Text("Go to server-rendered sample")));
    }
}
