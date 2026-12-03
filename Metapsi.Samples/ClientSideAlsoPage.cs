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
        public string Explainer { get; set; } = "All pages are server-side rendered. Some of them have also client-side rendered areas, like this one";
        public ClientSideOnlyArea.Model ClientModel { get; set; } = new ClientSideOnlyArea.Model(); // <- It's a good practice to initialze all properties, it reduces undefined references client-side
    }

    public static async Task<Model> LoadModel(string postApiUrl)
    {
        var model = new Model();
        model.ClientModel.PostUrl = postApiUrl;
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
                ClientSideOnlyArea.ClientSideView));
    }
}