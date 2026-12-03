using Metapsi.Html;
using Metapsi.Samples;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Metapsi.Scenario.MVC.Controllers
{
    public class SamplesController : Controller
    {
        public async Task<ActionResult> ServerSide()
        {
            var model = await ServerSideOnlyPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var document = HtmlBuilder.FromDefault(GlobalServices.ResourceResolver, b => ServerSideOnlyPage.ServerSideOnly(b, model));
            return Content(document.ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }
    }
}
