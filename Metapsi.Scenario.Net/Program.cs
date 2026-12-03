using Metapsi.Samples;
using Metapsi.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

public interface IGlobalServices
{
    INotesRepository Notes { get; }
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
    public GlobalServices(INotesRepository notes)
    {
        Notes = notes;
    }

    public INotesRepository Notes { get; }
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
        // Extract browser language here
        var browserLanguage = string.Empty;
        double bestQuality = -1;
        foreach (var language in httpContext.Request.GetTypedHeaders().AcceptLanguage)
        {
            var quality = language.Quality ?? 1;
            if (language.Value.Value != "*" && quality > bestQuality)
            {
                bestQuality = quality;
                browserLanguage = language.Value.Value;
            }
        }
        return new IUserService.User()
        {
            UserId = "user",
            UserName = "User",
            BrowserLanguage = browserLanguage
        };
    }
}

public class RoutesService : IRoutesService
{
    public const string ServerSidePage = "server-side";
    public const string ClientSidePage = "client-side";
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

    public async Task<string> GetPostNoteApiUrl()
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

    public INotesRepository Notes => globalServices.Notes;
    public IUserService User { get; }
    public IRoutesService Routes { get; }
}

public class Program
{
    public static async Task Main()
    {
        var globalServices = new GlobalServices(new NotesRepository());

        var builder = WebApplication.CreateBuilder().AddMetapsi();

        builder.Services.AddSingleton<IGlobalServices>(globalServices);
        builder.Services.AddTransient<IRequestServices>(services =>
        {
            var httpContext = services.GetRequiredService<IHttpContextAccessor>().HttpContext;
            return new RequestServices(globalServices, httpContext);
        });

        var webApp = builder.Build();
        webApp.Urls.Add("http://localhost:5000");
        webApp.UseMetapsi();

        webApp.MapGet("/", async (IRequestServices services) => Results.Redirect(await services.Routes.GetServerPageUrl()));

        webApp.MapGet("/server-side", async (IRequestServices services) =>
        {
            var model = await ServerSideOnlyPage.LoadModel(await services.Routes.GetClientPageUrl());

            return MetapsiResult.Html(Metapsi.Samples.ServerSideOnlyPage.ServerSideOnly, model);

        }).WithName(RoutesService.ServerSidePage);

        webApp.MapGet("/client-side", async (IRequestServices services) =>
        {
            var user = await services.User.GetUser();
            var model = await ClientSideAlsoPage.LoadModel(await services.Routes.GetPostNoteApiUrl(), await services.Routes.GetServerPageUrl());

            return MetapsiResult.Html(Metapsi.Samples.ClientSideAlsoPage.ClientSideAlso, model);

        }).WithName(RoutesService.ClientSidePage);

        webApp.MapPost("/perfectly-normal-api", async (ClientSideOnlyArea.PostNoteRequest note, IRequestServices services, HttpContext httpContext) =>
        {
            await ClientSideOnlyArea.PostNote(
                note,
                new CfHttpResponse(httpContext.Response),
                services.User,
                services.Notes,
                Metapsi.Default.JsonSerializer);

            //var user = await services.User.GetUser();
            //if (user == null)
            //{
            //    return Results.Forbid();
            //}

            //await services.Notes.SaveNote(new INotesRepository.Note()
            //{
            //    Content = note.Note,
            //    Id = Guid.NewGuid().ToString(),
            //    Timestamp = DateTime.UtcNow,
            //    UserId = user.UserId
            //});
            //var userNotes = await services.Notes.LoadNotes(user.UserId);
            //return Results.Ok(new ClientSideOnlyArea.PostNoteResponse()
            //{
            //    Notes = userNotes.Select(x => new ClientSideOnlyArea.Note()
            //    {
            //        TakenAt = x.Timestamp.ToString(""),
            //        Text = x.Content,
            //        UserName = user.UserName
            //    }).ToList()
            //});

        }).WithName(RoutesService.PostMessageApi);

        await webApp.RunAsync();
    }
}