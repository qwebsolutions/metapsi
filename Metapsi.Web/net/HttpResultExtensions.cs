using Metapsi.Html;
using Metapsi.Syntax;
using Microsoft.AspNetCore.Http;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Metapsi.Web;

public static class MetapsiResult
{
    public static IResult Html(System.Action<HtmlBuilder> b, ToHtmlOptions toHtmlOptions)
    {
        if (toHtmlOptions == null)
        {
            throw new ArgumentNullException(nameof(toHtmlOptions));
        }
        return new MetapsiHtmlBuilderResult(b, toHtmlOptions);
    }

    public static IResult Html(System.Action<HtmlBuilder> build)
    {
        return Html(build, Default.ToHtmlOptions);
    }

    public static IResult Html<TModel>(System.Action<HtmlBuilder, TModel> build, TModel model)
    {
        return Html(b => build(b, model));
    }

    public static IResult Js(System.Action<ModuleBuilder> build, ToJavaScriptOptions toJavaScriptOptions)
    {
        if (toJavaScriptOptions == null)
        {
            throw new ArgumentNullException(nameof(toJavaScriptOptions));
        }
        return new MetapsiJsBuilderResult(build, Default.JsonSerializer, toJavaScriptOptions);
    }

    public static IResult Js(System.Action<ModuleBuilder> build)
    {
        return Js(build, Default.ToJavaScriptOptions);
    }

    public static IResult Css(System.Action<StylesheetBuilder> build, ToCssOptions toCssOptions)
    {
        if (toCssOptions == null)
        {
            throw new ArgumentNullException(nameof(toCssOptions));
        }
        return new MetapsiCssBuilderResult(build, toCssOptions);
    }

    public static IResult Css(System.Action<StylesheetBuilder> build)
    {
        return Css(build, Default.ToCssOptions);
    }
}

internal class MetapsiHtmlBuilderResult : IResult
{
    private readonly Action<HtmlBuilder> build;
    private readonly ToHtmlOptions toHtmlOptions;

    public MetapsiHtmlBuilderResult(System.Action<HtmlBuilder> build, ToHtmlOptions toHtmlOptions)
    {
        this.build = build;
        this.toHtmlOptions = toHtmlOptions;
    }

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        var resolver = httpContext.GetResourceResolver();
        var htmlBuilder = new HtmlBuilder(resolver, Default.Hasher);
        build(htmlBuilder);
        IDependencyResolver dependencyResolver = ResourceRepository.Default.GetDependencyResolver(new ResourceBuilderOptions(Default.JsonSerializer, Default.ToJavaScriptOptions, Default.ToCssOptions));
        await httpContext.WriteHtmlDocumentResponse(htmlBuilder.GetHtmlDocument(dependencyResolver), toHtmlOptions);
    }
}

internal class MetapsiJsBuilderResult : IResult
{
    private readonly Action<ModuleBuilder> build;
    private readonly IJsonSerializer jsonSerializer;
    private readonly ToJavaScriptOptions toJavaScriptOptions;

    public MetapsiJsBuilderResult(System.Action<ModuleBuilder> build, IJsonSerializer jsonSerializer, ToJavaScriptOptions toJavaScriptOptions)
    {
        this.build = build;
        this.jsonSerializer = jsonSerializer;
        this.toJavaScriptOptions = toJavaScriptOptions;
    }

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        var resolver = httpContext.GetResourceResolver();
        var moduleBuilder = new ModuleBuilder(resolver, Default.Hasher);
        this.build(moduleBuilder);
        //var module = ModuleBuilder.New(resolver, this.build);
        await httpContext.WriteJsModuleResponse(moduleBuilder.Module, toJavaScriptOptions, jsonSerializer);
    }
}

internal class MetapsiCssBuilderResult : IResult
{
    private readonly Action<StylesheetBuilder> build;
    private readonly ToCssOptions toCssOptions;

    public MetapsiCssBuilderResult(System.Action<StylesheetBuilder> build, ToCssOptions toCssOptions)
    {
        this.build = build;
        this.toCssOptions = toCssOptions;
    }

    public async Task ExecuteAsync(HttpContext httpContext)
    {
        var resolver = httpContext.GetResourceResolver();
        httpContext.Response.ContentType = "text/css; charset=UTF-8";
        await httpContext.Response.WriteAsync(StylesheetBuilder.GetCss(this.build, resolver, this.toCssOptions));
    }
}