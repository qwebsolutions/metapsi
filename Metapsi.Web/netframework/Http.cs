using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Metapsi.Web;

public class CfHttpRequest
{
    public CfHttpRequest(System.Web.HttpRequest request)
    {
        Request = request;
    }

    /// <summary>
    /// Original request
    /// </summary>
    public System.Web.HttpRequest Request { get; }
}

public class CfHttpResponse
{
    public CfHttpResponse(System.Web.HttpResponse response)
    {
        Response = response;
    }

    /// <summary>
    /// Original HTTP response
    /// </summary>
    public System.Web.HttpResponse Response { get; }
}

public class CfHttpContext
{
    public CfHttpContext(System.Web.HttpContext context)
    {
        Context = context;
        Request = new CfHttpRequest(context.Request);
        Response = new CfHttpResponse(context.Response);
    }

    public Metapsi.Web.CfHttpRequest Request { get; private set; }
    public Metapsi.Web.CfHttpResponse Response { get;private set; }

    /// <summary>
    /// Original HTTP context
    /// </summary>
    public System.Web.HttpContext Context { get; }
}

public static partial class HttpExtensions
{
    public static string GetMimeTypeForFileExtension(string filePath)
    {
        var contentType = System.Web.MimeMapping.GetMimeMapping(filePath);
        return contentType;
    }

    public static Stream BodyStream(this CfHttpRequest request)
    {
        return request.Request.InputStream;
    }

    public static Stream BodyStream(this CfHttpResponse response)
    {
        return response.Response.OutputStream;
    }

    public static string GetHeader(this CfHttpRequest httpRequest, string key)
    {
        return httpRequest.Request.Headers[key];
    }

    public static async Task WriteAsync(this CfHttpResponse response, string content)
    {
        response.Response.Write(content);
    }

    public static async Task WriteAsync(this CfHttpResponse response, byte[] content)
    {
        response.Response.BinaryWrite(content);
    }

    public static async Task WriteFileAsync(this CfHttpResponse response, string filePath)
    {
        response.Response.TransmitFile(filePath);
    }

    public static void SetContentLengthHeader(this CfHttpResponse response, long contentLength)
    {
        response.Response.Headers["Content-Length"] = contentLength.ToString();
    }

    public static void SetContentTypeHeader(this CfHttpResponse response, string contentType)
    {
        response.Response.ContentType = contentType;
    }
    public static void SetCacheControlHeader(this CfHttpResponse response, string value)
    {
        var cache = response.Response.Cache;
        foreach (var part in value.Split(','))
        {
            var directive = part.Trim();
            if (directive.Length == 0)
                continue;

            var name = directive;
            string argument = null;
            var equalsIndex = directive.IndexOf('=');
            if (equalsIndex >= 0)
            {
                name = directive.Substring(0, equalsIndex).Trim();
                argument = directive.Substring(equalsIndex + 1).Trim().Trim('"');
            }

            switch (name.ToLowerInvariant())
            {
                case "public":
                    cache.SetCacheability(System.Web.HttpCacheability.Public);
                    break;
                case "private":
                    cache.SetCacheability(System.Web.HttpCacheability.Private);
                    break;
                case "no-cache":
                    cache.SetCacheability(System.Web.HttpCacheability.NoCache);
                    break;
                case "no-store":
                    cache.SetNoStore();
                    break;
                case "no-transform":
                    cache.SetNoTransforms();
                    break;
                case "must-revalidate":
                    cache.SetRevalidation(System.Web.HttpCacheRevalidation.AllCaches);
                    break;
                case "proxy-revalidate":
                    cache.SetRevalidation(System.Web.HttpCacheRevalidation.ProxyCaches);
                    break;
                case "max-age" when int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out var maxAge):
                    cache.SetMaxAge(TimeSpan.FromSeconds(maxAge));
                    break;
                case "s-maxage" when int.TryParse(argument, NumberStyles.None, CultureInfo.InvariantCulture, out var proxyMaxAge):
                    cache.SetProxyMaxAge(TimeSpan.FromSeconds(proxyMaxAge));
                    break;
                default:
                    cache.AppendCacheExtension(directive);
                    break;
            }
        }
    }

    public static async Task SetStatusCode(this CfHttpResponse httpResponse, int statusCode)
    {
        httpResponse.Response.StatusCode = statusCode;
    }
}