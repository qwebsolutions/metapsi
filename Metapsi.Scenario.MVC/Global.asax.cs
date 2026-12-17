using Metapsi;
using Metapsi.Html;
using Metapsi.Samples;
using System;
using System.Security.Cryptography;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Metapsi.Scenario.MVC
{
    public class MvcApplication : System.Web.HttpApplication
    {
        public static ResourceRepository WebResources = new ResourceRepository(new NewtonsoftJsonSerializer(), new Hasher());

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Metapsi.Html.AutoRegister.All(WebResources);
            WebResources.Register(new SharedApp().GetModule());
            WebResources.Register(new TestClientApp().GetModule());
            WebResources.Register(new LiveMessagesControl().GetModule());
        }
    }
}

public class WebApplicationBuilder
{
    public WebApplicationBuilder(
        Metapsi.IJsonSerializer jsonSerializer,
        Metapsi.IHasher hasher,
        IResourcePathResolver resourcePathResolver,
        Metapsi.Web.IResourceWriter resourceWriter = null)
    {
        this.JsonSerializer = jsonSerializer;
        this.Hasher = hasher;
        this.ResourcePathResolver = resourcePathResolver;
        this.ResourceRepository = new ResourceRepository(jsonSerializer, hasher);
        if (resourceWriter == null)
        {
            resourceWriter = new Metapsi.Web.DirectResourceWriter(this.ResourceRepository);
        }
        //this.DependencyResolver = new Metapsi.Html.DependencyResolver(this.ResourceRepository);
        this.ResourceWriter = resourceWriter;
    }
    
    public IJsonSerializer JsonSerializer { get; }
    public IHasher Hasher { get; }
    public IResourcePathResolver ResourcePathResolver { get; }
    public ResourceRepository ResourceRepository { get; }
    public Metapsi.Html.IDependencyResolver DependencyResolver { get; }
    public Metapsi.Web.IResourceWriter ResourceWriter { get; }
}

public class Hasher : IHasher
{
    public string Hash(byte[] content)
    {

        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(content);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}