using Metapsi.Html;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Metapsi.Web
{
    public static class WebServerExtensions
    {
        public static WebApplicationBuilder AddMetapsi(
           this WebApplicationBuilder builder)
        {
            builder.Services.TryAddSingleton<IResourceWriter>(new DirectResourceWriter(ResourceRepository.Default));
            //builder.Services.TryAddSingleton<IDependencyResolver>(new DependencyResolver(ResourceRepository.Default));
            builder.Services.AddHttpContextAccessor();
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.PropertyNamingPolicy = null;
                options.SerializerOptions.WriteIndented = true;
                options.SerializerOptions.PropertyNameCaseInsensitive = true;
            });

            return builder;
        }

        public static RouteHandlerBuilder UseMetapsi(this IEndpointRouteBuilder endpoint)
        {
            ResourceRepository.Default.AutoRegisterModules();
            return endpoint.UseResourceFiles();
        }

        public static ResourceBuilderOptions GetResourceOptions(this HttpContext httpContext)
        {
            var resourceOptions = httpContext.RequestServices.GetService<ResourceBuilderOptions>();
            if (resourceOptions == null)
            {
                var resourceResolver = httpContext.GetResourceResolver();
                resourceOptions = new ResourceBuilderOptions(
                    Default.JsonSerializer,
                    Default.ToJavaScriptOptions,
                    Default.ToCssOptions);
            }

            return resourceOptions;
        }

        public static IResourcePathResolver GetResourceResolver(this HttpContext httpContext)
        {
            return new ResourcePathResolver(httpContext, ResourceRepository.Default);
        }

        public static IResourceWriter GetResourceWriter(this HttpContext httpContext)
        {
            return httpContext.RequestServices.GetService<IResourceWriter>();
        }
        public static IDependencyResolver GetDependencyResolver(this HttpContext httpContext)
        {
            return httpContext.RequestServices.GetService<IDependencyResolver>();
        }

        public static HtmlDocument BuildHtmlDocument(this HttpContext httpContext, Action<HtmlBuilder> buildHtml)
        {
            var htmlBuilder = new HtmlBuilder(httpContext.GetResourceResolver(), Default.Hasher);
            buildHtml(htmlBuilder);
            return htmlBuilder.GetHtmlDocument(httpContext.GetDependencyResolver());
        }

        public static RouteHandlerBuilder UseResourceFiles(this IEndpointRouteBuilder endpoint)
        {
            return endpoint.MapGet("/resource/{package}/{version}/{**fileName}", async (HttpContext httpContext, string package, string version, string fileName) =>
            {
                var resourceWriter = httpContext.GetResourceWriter();
                var resourceResolver = httpContext.GetResourceResolver();
                var resourceIdentifier = new ResourceIdentifier(package, version, fileName);
                await resourceWriter.WriteAsync(
                    new CfHttpResponse(httpContext.Response),
                    resourceResolver,
                    resourceIdentifier,
                    httpContext.GetResourceOptions());

            }).WithName(ResourcePathResolver.ResourceEndpointName);
        }


        public static async Task WriteHtmlDocumentResponse(
            this HttpContext httpContext,
            HtmlDocument document,
            ToHtmlOptions options = null)
        {
            if (options == null)
            {
                options = Default.ToHtmlOptions;
            }
            string html = document.ToHtml(options);
            httpContext.Response.ContentType = System.Net.Mime.MediaTypeNames.Text.Html;
            httpContext.Response.ContentLength = Encoding.UTF8.GetByteCount(html);
            await httpContext.Response.WriteAsync(html);
        }

        public static Task WriteJsModuleResponse(this HttpContext httpContext, Metapsi.Syntax.Module module, ToJavaScriptOptions options = null, Metapsi.IJsonSerializer jsonSerializer = null)
        {
            if (jsonSerializer == null) jsonSerializer = Default.JsonSerializer;
            if (options == null) options = Default.ToJavaScriptOptions;
            return Metapsi.Web.HttpExtensions.WriteJsModuleResponse(new CfHttpResponse(httpContext.Response), module, jsonSerializer, options);
        }

        public static async Task WriteCssFile(this HttpContext httpContext, CssFile cssFile, ToCssOptions options = null)
        {
            var resourceResolver = httpContext.GetResourceResolver();
            httpContext.Response.ContentType = "text/css; charset=UTF-8";
            var content = cssFile.GetContent(resourceResolver, Default.JsonSerializer, Default.Hasher, new ResourceBuilderOptions(Default.JsonSerializer, Default.ToJavaScriptOptions, Default.ToCssOptions));
            await content.WriteAsync(httpContext.Response.Body);
            //await httpContext.Response.WriteAsync(cssFile.ToCss(resourceResolver, options));
        }
    }

    public static class ServerActionExtensions
    {
        public static async Task<object> Run(this ServerAction.Call serverAction, System.Collections.Generic.IEnumerable<System.Type> whitelistClasses, object[] services)
        {
            return await serverAction.Run(whitelistClasses, Default.JsonSerializer, services);
        }
    }
}