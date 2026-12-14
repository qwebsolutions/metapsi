using Metapsi.Html;
using Metapsi.Syntax;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Metapsi.Web;

public interface IResourceWriter
{
    //public class ResourceOptions
    //{
    //    public ResourceOptions(
    //        Metapsi.IResourceResolver resourceResolver,
    //        Metapsi.IJsonSerializer jsonSerializer,
    //        ToJavaScriptOptions toJavaScriptOptions,
    //        ToCssOptions toCssOptions)
    //    {
    //        this.ResourceResolver = resourceResolver;
    //        this.JsonSerializer = jsonSerializer;
    //        this.ToJavaScriptOptions = toJavaScriptOptions;
    //        this.ToCssOptions = toCssOptions;
    //    }

    //    public IResourceResolver ResourceResolver { get; }
    //    public Metapsi.IJsonSerializer JsonSerializer { get; }
    //    public ToJavaScriptOptions ToJavaScriptOptions { get; }
    //    public ToCssOptions ToCssOptions { get; }
    //}

    Task WriteAsync(
        CfHttpResponse intoResponse,
        ResourceIdentifier resourceIdentifier,
        ResourceBuilderOptions options);
}
