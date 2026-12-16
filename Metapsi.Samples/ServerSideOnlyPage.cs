using Metapsi.Html;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public static class ServerSideOnlyPage
{
    public class Model
    {
        public Model(string clientSideUrl, string customElementUrl)
        {
            this.ClientSideRoute = clientSideUrl;
            CustomElementRoute = customElementUrl;
        }

        public string Title { get; set; } = "Server-side only page";
        public string Explainer { get; set; } = "This page is served as plain HTML. It doesn't need any JavaScript, so none is included.";
        public string ClientSideRoute { get; }
        public string CustomElementRoute { get; }
        public List<Message> Messages { get; set; } = new List<Message>();
    }

    public class Message
    {
        public string UserName { get; set; } = "";
        public string Text { get; set; } = "";
        public string PostedAt { get; set; } = "";
    }

    public static async Task<Model> LoadModel(IUserService userService, IMessagesRepository messagesRepository, IRoutesService routesService)
    {
        var model = new Model(await routesService.GetClientPageUrl(), await routesService.GetCustomElementPageUrl());
        var user = await userService.GetUser();
        var messages = await messagesRepository.LoadMessages(user.UserId);
        model.Messages = messages.Select(x => new Message()
        {
            UserName = user.UserName,
            Text = x.Content,
            PostedAt = x.Timestamp.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " UTC"
        }).ToList();
        return model;
    }

    public static void ServerSideOnly(HtmlBuilder b, Model model)
    {
        b.Require(Stylesheet.DefaultText());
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
            model.Messages.Any()
                ? b.HtmlUl(
                    b =>
                    {
                        b.AddClass(Stylesheet.Messages);
                    },
                    model.Messages.Select(x => b.HtmlLi(
                        b.HtmlSpan(
                            b =>
                            {
                                b.AddClass(Stylesheet.MessageTime);
                            },
                            b.Text($"{x.UserName} · {x.PostedAt}")),
                        b.HtmlSpan(b.Text(x.Text)))).ToList())
                : b.HtmlDiv(
                    b =>
                    {
                        b.AddClass(Stylesheet.EmptyState);
                    },
                    b.Text("You have no messages")),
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
                    b.SetHref(model.CustomElementRoute);
                },
                b.Text("Custom element sample")));
    }
}
