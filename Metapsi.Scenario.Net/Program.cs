using Metapsi;
using Metapsi.Html;
using Metapsi.Samples;
using Metapsi.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

public interface IGlobalServices
{
    IMessagesRepository Messages { get; }
}

public interface IRequestServices : IGlobalServices
{
    IUserService User { get; }
    IRoutesService Routes { get; }
}

/// <summary>
/// The singletons here
/// </summary>
public class GlobalServices : IGlobalServices
{
    public GlobalServices(IMessagesRepository messages)
    {
        Messages = messages;
    }

    public IMessagesRepository Messages { get; }
}

public class UserService : IUserService
{
    private readonly HttpContext httpContext;

    public UserService(HttpContext httpContext)
    {
        this.httpContext = httpContext;
    }

    public async Task<IUserService.User> GetUser()
    {
        return new IUserService.User()
        {
            UserId = "user",
            UserName = "User"
        };
    }
}

public class RoutesService : IRoutesService
{
    public const string ServerSidePage = "server-side";
    public const string ClientSidePage = "client-side";
    public const string CustomElementPage = "custom-element";
    public const string GetMessagesApi = "get-messages-api";
    public const string PostMessageApi = "post-message-api";

    private readonly HttpContext httpContext;

    public RoutesService(HttpContext httpContext)
    {
        this.httpContext = httpContext;
    }

    public async Task<string> GetClientPageUrl()
    {
        return GetUrl(ClientSidePage);
    }

    public async Task<string> GetCustomElementPageUrl()
    {
        return GetUrl(CustomElementPage);
    }

    public async Task<string> GetLoadMessagesApi()
    {
        return GetUrl(GetMessagesApi);
    }

    public async Task<string> GetPostMessageApiUrl()
    {
        return GetUrl(PostMessageApi);
    }

    public async Task<string> GetServerPageUrl()
    {
        return GetUrl(ServerSidePage);
    }

    private string GetUrl(string name)
    {
        var linkGenerator = httpContext.RequestServices.GetRequiredService<LinkGenerator>();
        return linkGenerator.GetPathByName(name);
    }
}

public class RequestServices : IRequestServices
{
    private readonly GlobalServices globalServices;

    public RequestServices(GlobalServices globalServices, HttpContext httpContext)
    {
        this.globalServices = globalServices;
        this.User = new UserService(httpContext);
        this.Routes = new RoutesService(httpContext);
    }

    public IMessagesRepository Messages => globalServices.Messages;
    public IUserService User { get; }
    public IRoutesService Routes { get; }
}

//public class OverrideDependencies : IDependencyResolver
//{
//    public OverrideDependencies()
//    {

//    }
//    public IInlineImport GetImport(IDependency dependency)
//    {
//        throw new System.NotImplementedException();
//    }

//    public IResourceContent GetResolvingResource(IDependency dependency)
//    {
//        throw new System.NotImplementedException();
//    }
//}

public class Program
{
    public static async Task Main()
    {
        var globalServices = new GlobalServices(new MessagesRepository());

        var builder = WebApplication.CreateBuilder();
        //builder.Services.AddSingleton<IDependencyResolver>(new OverrideDependencies());
        builder.AddMetapsi();

        builder.Services.AddSingleton<IGlobalServices>(globalServices);
        builder.Services.AddTransient<IRequestServices>(services =>
        {
            var httpContext = services.GetRequiredService<IHttpContextAccessor>().HttpContext;
            return new RequestServices(globalServices, httpContext);
        });

        //ResourceRepository.Default.Register(
        //    new CssFile("samples","styles")
        //    .Add(Stylesheet.DefaultText()));
        //ResourceRepository.Default.Register(
        //    new JsModuleFile("samples", "alert-test").Add(new JsFragment("alert-test", b =>
        //    {
        //        b.Call(
        //            b =>
        //            {
        //                b.Alert("TEST!");
        //            });
        //    })));
        //ResourceRepository.Default.Register(new SharedApp().GetModule());
        //ResourceRepository.Default.Register(new TestClientApp().GetModule());

        var webApp = builder.Build();
        webApp.Urls.Add("http://localhost:5000");
        webApp.UseMetapsi();

        webApp.MapGet("/", async (IRequestServices services) => Results.Redirect(await services.Routes.GetServerPageUrl()));

        webApp.MapGet("/server-side", async (IRequestServices services) =>
        {
            var model = await ServerSideOnlyPage.LoadModel(services.User, services.Messages, services.Routes);

            return MetapsiResult.Html(Metapsi.Samples.ServerSideOnlyPage.ServerSideOnly, model);

        }).WithName(RoutesService.ServerSidePage);

        webApp.MapGet("/client-side", async (IRequestServices services) =>
        {
            var model = await ClientSideAlsoPage.LoadModel(services.User, services.Messages, services.Routes);

            return MetapsiResult.Html(Metapsi.Samples.ClientSideAlsoPage.ClientSideAlso, model);

        }).WithName(RoutesService.ClientSidePage);

        webApp.MapGet("/custom-element-page", async (IRequestServices services) =>
        {
            var model = await CustomElementPage.LoadModel(services.User, services.Messages, services.Routes);

            return MetapsiResult.Html(Metapsi.Samples.CustomElementPage.ContainsCustomElement, model);

        }).WithName(RoutesService.CustomElementPage);

        webApp.MapGet("/get-messages", async (IRequestServices services) =>
        {
            return await CustomElementPage.LoadMessages(services.User, services.Messages);

        }).WithName(RoutesService.GetMessagesApi);

        webApp.MapPost("/perfectly-normal-post-api", async (SharedApp.PostMessageRequest message, IRequestServices services, HttpContext httpContext) =>
        {
            await SharedApp.PostMessage(
                message,
                new CfHttpResponse(httpContext.Response),
                services.User,
                services.Messages,
                Metapsi.Default.JsonSerializer);

        }).WithName(RoutesService.PostMessageApi);

        await webApp.RunAsync();
    }
}