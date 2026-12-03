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
        public string ServerSideRoute { get; set; }
        public ClientSideOnlyArea.Model ClientModel { get; set; } = new ClientSideOnlyArea.Model(); // <- It's a good practice to initialze all properties, it reduces undefined references client-side
    }

    public static async Task<Model> LoadModel(
        IUserService userService,
        INotesRepository notesRepository,
        IRoutesService routesService)
    {
        var user = await userService.GetUser();
        if (user == null)
        {
            throw new System.Exception("No user");
        }

        var notes = await notesRepository.LoadNotes(user.UserId);

        var model = new Model();
        model.ServerSideRoute = await routesService.GetServerPageUrl();
        model.ClientModel.PostUrl = await routesService.GetPostNoteApiUrl();
        model.ClientModel.Notes = ClientSideOnlyArea.ToDisplayNotes(notes, userId =>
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
