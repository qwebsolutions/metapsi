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
        public string Explainer { get; set; } = "All pages are server-side rendered. Some of them have also client-side rendered areas, like this one";
        public string ServerSideRoute { get; set; }
        public ClientSideOnlyArea.Model ClientModel { get; set; } = new ClientSideOnlyArea.Model(); // <- It's a good practice to initialze all properties, it reduces undefined references client-side
    }

    public static async Task<Model> LoadModel(string postApiUrl, string goToServerSideUrl)
    {
        var model = new Model();
        model.ServerSideRoute = goToServerSideUrl;
        model.ClientModel.PostUrl = postApiUrl;
        model.ClientModel.Notes.Add(new ClientSideOnlyArea.Note() { Text = "Notes are rendered client-side, from a list the server sent with the page", TakenAt = DateTime.UtcNow.AddMinutes(-3).ToString("s") + "Z" });
        model.ClientModel.Notes.Add(new ClientSideOnlyArea.Note() { Text = "Write a note below and press Take note", TakenAt = DateTime.UtcNow.AddMinutes(-2).ToString("s") + "Z" });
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
                    b.AddClass(Stylesheet.Panel);
                },
                b.HtmlSpan(
                    b =>
                    {
                        b.AddClass(Stylesheet.Explainer);
                    },
                    b.Text(model.Explainer))),
            b.ClientSide(
                model.ClientModel,
                ClientSideOnlyArea.ClientSideView),
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ServerSideRoute);
                },
                b.Text("Go to server-rendered sample")));
    }
}
