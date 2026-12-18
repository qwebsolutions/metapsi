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
        public static ResourceBuilderOptions ResourceBuilderOptions = new ResourceBuilderOptions(WebResources.JsonSerializer, new ToJavaScriptOptions(), new ToCssOptions());

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Metapsi.AutoRegister.All(WebResources);
            WebResources.Register(ResourceBuilderOptions, new SharedApp().GetModule(), false);
            WebResources.Register(ResourceBuilderOptions, new TestClientApp().GetModule(), true);
            WebResources.Register(ResourceBuilderOptions, new LiveMessagesControl().GetModule(), true);
        }
    }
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