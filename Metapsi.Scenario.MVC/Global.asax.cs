using Metapsi;
using Metapsi.Html;
using Metapsi.Samples;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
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
            WebResources.Register(Metapsi.ClientAppExtensions.ClientAppJsModule<SharedApp>());
            WebResources.Register(Metapsi.ClientAppExtensions.ClientAppJsModule<TestClientApp>());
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