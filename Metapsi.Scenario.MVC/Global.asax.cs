using Metapsi.Html;
using Metapsi.Samples;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Metapsi.Scenario.MVC
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Metapsi.Html.AutoRegister.All(Metapsi.Html.WebResourceProvider.Default);
            Metapsi.Html.WebResourceProvider.Default.RegisterJsModuleFile(Metapsi.ClientAppExtensions.ClientAppJsModule<SharedApp>());
            Metapsi.Html.WebResourceProvider.Default.RegisterJsModuleFile(Metapsi.ClientAppExtensions.ClientAppJsModule<TestClientApp>());
        }
    }
}
