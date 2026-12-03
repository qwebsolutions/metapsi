using Metapsi.Html;
using System.Threading.Tasks;

namespace Metapsi.Samples;

public static class ServerSideOnlyPage
{
    public class Model
    {
        public Model(string clientSideUrl)
        {
            this.ClientSideRoute = clientSideUrl;
        }

        public string Title { get; set; } = "Server-side only page";
        public string Explainer { get; set; } = "This shows a server-side-only rendered page. No JS is used, because it's not needed";
        public string ClientSideRoute { get; }
    }

    public static async Task<Model> LoadModel(string goToClientSideUrl)
    {
        return new Model(goToClientSideUrl);
    }

    public static void ServerSideOnly(HtmlBuilder b, Model model)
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
            b.HtmlA(
                b =>
                {
                    b.AddClass(Stylesheet.Link);
                    b.SetHref(model.ClientSideRoute);
                },
                b.Text("Go to client-rendered sample")));
    }
}
