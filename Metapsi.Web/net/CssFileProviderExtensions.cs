using Metapsi.Html;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Linq;

namespace Metapsi.Web;

public static partial class CssFileProviderExtensions
{
    public static void AddCssFiles(
        this IServiceCollection services,
        Action<CssFileProviderOptions> register)
    {
        services.TryAddSingleton(CssFileProvider.Singleton);
        CssFileProviderOptions options = new CssFileProviderOptions();
        register(options);
        foreach (var cssFile in options.CssFiles.Distinct())
        {
            if (CssFileProvider.Singleton.CssFiles.Any(x => x.Name == cssFile.Name))
            {
                throw new System.Exception($"CssFile {cssFile.Name} already registered");
            }
            CssFileProvider.Singleton.CssFiles.Add(cssFile);
        }
    }

    public static RouteHandlerBuilder UseCssFiles(this WebApplication app)
    {
        var cssFileProvider = app.Services.GetService<CssFileProvider>();
        if (cssFileProvider != null)
        {
            return app.MapGet("/metapsi-css-file/{*cssFilePath}",
                async (HttpContext httpContext, string cssFilePath, CssFileProvider provider) =>
                {
                    var cssFile = provider.CssFiles.SingleOrDefault(x=>x.Name == cssFilePath);
                    if (cssFile != null)
                    {
                        try
                        {
                            new CfHttpContext(httpContext).Response.SetCacheControlHeader("public,max-age=31536000");
                            await httpContext.WriteCssFile(cssFile, new ToCssOptions() { IndentSpaces = 0 });
                            return;
                        }
                        catch (Exception ex)
                        {
                            httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                        }
                    }
                    else
                    {
                        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                    }
                });
        }
        else
            return null;
    }
}