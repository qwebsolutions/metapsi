using Metapsi.Samples;
using Metapsi.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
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

public interface INotesRepository
{
    public class Note
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Content { get; set; }
    }

    Task SaveNote(Note note);
    Task<IEnumerable<Note>> LoadNotes(string userId);
}

public interface IUserService
{
    public class User
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string BrowserLanguage { get; set; }
    }

    Task<User> GetUser();
}

public interface IRoutesService
{
    Task<string> GetServerPageUrl();
    Task<string> GetClientPageUrl();
    Task<string> GetPostNoteApiUrl();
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

public class NotesRepository : INotesRepository
{
    private readonly ConcurrentDictionary<string, List<INotesRepository.Note>> notes = new();

    public async Task<IEnumerable<INotesRepository.Note>> LoadNotes(string userId)
    {
        if (notes.TryGetValue(userId, out var userNotes))
        {
            return userNotes;
        }
        return new List<INotesRepository.Note>();
    }

    public async Task SaveNote(INotesRepository.Note note)
    {

    }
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
    private readonly HttpContext httpContext;

    public RoutesService(HttpContext httpContext)
    {
        this.httpContext = httpContext;
    }

    public async Task<string> GetClientPageUrl()
    {
        return GetUrl(Program.ClientSidePage);
    }

    public async Task<string> GetPostNoteApiUrl()
    {
        return GetUrl(Program.PostMessageApi);
    }

    public async Task<string> GetServerPageUrl()
    {
        return GetUrl(Program.ServerSidePage);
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
    public const string ServerSidePage = "server-side";
    public const string ClientSidePage = "client-side";
    public const string PostMessageApi = "post-message-api";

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

        }).WithName(ServerSidePage);

        webApp.MapGet("/client-side", async (IRequestServices services) =>
        {
            var user = await services.User.GetUser();
            var model = await ClientSideAlsoPage.LoadModel(await services.Routes.GetPostNoteApiUrl(), await services.Routes.GetServerPageUrl());

            return MetapsiResult.Html(Metapsi.Samples.ClientSideAlsoPage.ClientSideAlso, model);

        }).WithName(ClientSidePage);

        webApp.MapPost("/perfectly-normal-api", async (ClientSideOnlyArea.PostNoteRequest note) =>
        {
            return Results.Ok();
        }).WithName(PostMessageApi);

        await webApp.RunAsync();
    }
}