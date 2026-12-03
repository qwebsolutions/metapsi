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
            var document = HtmlBuilder.FromDefault(new MvcResourceResolver(Url), b => ServerSideOnlyPage.ServerSideOnly(b, model));
            return Content(document.ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        public async Task<ActionResult> ClientSide()
        {
            var model = await ClientSideAlsoPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var document = HtmlBuilder.FromDefault(new MvcResourceResolver(Url), b => ClientSideAlsoPage.ClientSideAlso(b, model));
            return Content(document.ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        [HttpPost]
        public async Task PostMessage()
        {
            var httpContext = System.Web.HttpContext.Current;
            var request = await new CfHttpRequest(httpContext.Request).ReadJsonBody<ClientSideOnlyArea.PostMessageRequest>(GlobalServices.JsonSerializer);
            await ClientSideOnlyArea.PostMessage(
                request,
                new CfHttpResponse(httpContext.Response),
                new UserService(User),
                GlobalServices.Messages,
                GlobalServices.JsonSerializer);
        }

        public async Task Resource(string package, string version, string fileName)
        {
            await GlobalServices.ResourceWriter.WriteAsync(
                package,
                version,
                fileName,
                new CfHttpResponse(System.Web.HttpContext.Current.Response),
                new MvcResourceResolver(Url).GetResourceOptions());
        }
    }
}
