using Metapsi.Samples;
using Metapsi.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

public class Program
{
    public const string ServerSidePage = "server-side";
    public const string ClientSidePage = "client-side";
    public const string PostMessageApi = "post-message-api";

    public static async Task Main()
    {
        var builder = WebApplication.CreateBuilder().AddMetapsi();
        var webApp = builder.Build();
        webApp.Urls.Add("http://localhost:5000");
        webApp.UseMetapsi();

        webApp.MapGet("/", (HttpContext httpContext) => Results.Redirect(httpContext.GetUrl(ServerSidePage)));

        webApp.MapGet("/server-side", async (HttpContext httpContext) =>
        {
            var model = await ServerSideOnlyPage.LoadModel(httpContext.GetUrl(ClientSidePage));

            return MetapsiResult.Html(Metapsi.Samples.ServerSideOnlyPage.ServerSideOnly, model);

        }).WithName(ServerSidePage);

        webApp.MapGet("/client-side", async (HttpContext httpContext) =>
        {
            var model = await ClientSideAlsoPage.LoadModel(httpContext.GetUrl(PostMessageApi), httpContext.GetUrl(ServerSidePage));

            return MetapsiResult.Html(Metapsi.Samples.ClientSideAlsoPage.ClientSideAlso, model);

        }).WithName(ClientSidePage);

        webApp.MapPost("/perfectly-normal-api", async ([FromBody] string message) =>
        {
            return Results.Ok();
        }).WithName(PostMessageApi);

        await webApp.RunAsync();
    }
}

public static class Extensions
{
    public static string GetUrl(this HttpContext httpContext, string name)
    {
        var linkGenerator = httpContext.RequestServices.GetRequiredService<LinkGenerator>();
        return linkGenerator.GetPathByName(name);
    }
}
