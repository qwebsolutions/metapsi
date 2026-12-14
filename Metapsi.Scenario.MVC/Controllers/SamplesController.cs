using Metapsi.Html;
using Metapsi.Samples;
using Metapsi.Web;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Metapsi.Scenario.MVC.Controllers
{
    public class SamplesController : Controller
    {
        public async Task<ActionResult> ServerSide()
        {
            var model = await ServerSideOnlyPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var document = HtmlBuilder.FromDefault(
                new MvcResourceResolver(Url),
                MvcApplication.WebResources.JsonSerializer,
                MvcApplication.WebResources.Hasher,
                new Metapsi.Html.DependencyResolver(MvcApplication.WebResources),
                b => ServerSideOnlyPage.ServerSideOnly(b, model));
            return Content(document.ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        public async Task<ActionResult> ClientSide()
        {
            var model = await ClientSideAlsoPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var document = HtmlBuilder.FromDefault(
                new MvcResourceResolver(Url),
                MvcApplication.WebResources.JsonSerializer,
                MvcApplication.WebResources.Hasher,
                new Metapsi.Html.DependencyResolver(MvcApplication.WebResources),
                b => ClientSideAlsoPage.ClientSideAlso(b, model));
            return Content(document.ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        [HttpPost]
        public async Task PostMessage()
        {
            var httpContext = System.Web.HttpContext.Current;
            var request = await new CfHttpRequest(httpContext.Request).ReadJsonBody<SharedApp.PostMessageRequest>(GlobalServices.JsonSerializer);
            await SharedApp.PostMessage(
                request,
                new CfHttpResponse(httpContext.Response),
                new UserService(User),
                GlobalServices.Messages,
                GlobalServices.JsonSerializer);
        }
    }
}
