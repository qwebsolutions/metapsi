using Metapsi.Html;
using System;
using System.Collections.Generic;

namespace Metapsi.Web;


public class CssFileProvider
{
    public HashSet<CssFile> CssFiles { get; set; } = new();
    internal static CssFileProvider Singleton { get; set; } = new CssFileProvider();
}

public class CssFileProviderOptions
{
    public HashSet<CssFile> CssFiles { get; set; } = new();
    // public IDependencyResolver Resolver { get; set; } = new JsOnlyResolver();
}

public static partial class StylesheetProviderExtensions
{
    public static void Add(this CssFileProviderOptions options, CssFile cssFile)
    {
        options.CssFiles.Add(cssFile);
    }
}