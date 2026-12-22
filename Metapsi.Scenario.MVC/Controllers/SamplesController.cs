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
            var htmlBuilder = MvcApplication.WebResources.GetHtmlBuilder(new MvcResourceResolver(Url));
            ServerSideOnlyPage.ServerSideOnly(htmlBuilder, model);
            return Content(htmlBuilder.GetHtmlDocument(MvcApplication.DependencyResolver).ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        public async Task<ActionResult> ClientSide()
        {
            var model = await ClientSideAlsoPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var htmlBuilder = MvcApplication.WebResources.GetHtmlBuilder(new MvcResourceResolver(Url));
            ClientSideAlsoPage.ClientSideAlso(htmlBuilder, model);
            return Content(htmlBuilder.GetHtmlDocument(MvcApplication.DependencyResolver).ToHtml(GlobalServices.ToHtmlOptions), "text/html");
        }

        public async Task<ActionResult> CustomElement()
        {
            var model = await CustomElementPage.LoadModel(new UserService(User), GlobalServices.Messages, new RoutesService(Url));
            var htmlBuilder = MvcApplication.WebResources.GetHtmlBuilder(new MvcResourceResolver(Url));
            CustomElementPage.ContainsCustomElement(htmlBuilder, model);
            return Content(htmlBuilder.GetHtmlDocument(MvcApplication.DependencyResolver).ToHtml(GlobalServices.ToHtmlOptions), "text/html");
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

        public async Task<ActionResult> GetMessages()
        {
            var httpContext = System.Web.HttpContext.Current;
            var request = await new CfHttpRequest(httpContext.Request).ReadJsonBody<SharedApp.PostMessageRequest>(GlobalServices.JsonSerializer);
            var messages = await CustomElementPage.LoadMessages(new UserService(User), GlobalServices.Messages);
            return Content(MvcApplication.WebResources.JsonSerializer.ToJson(messages), "application/json");
        }
    }
}
