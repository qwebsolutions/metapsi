using Metapsi.Html;
using Metapsi.Samples;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Metapsi.Scenario.MVC
{
    public static class GlobalServices
    {
        public static readonly Metapsi.IJsonSerializer JsonSerializer = new NewtonsoftJsonSerializer();
        public static readonly IMessagesRepository Messages = new MessagesRepository();
        public static readonly ToHtmlOptions ToHtmlOptions = new ToHtmlOptions(JsonSerializer, Metapsi.Default.ToJavaScriptOptions, Metapsi.Default.ToCssOptions);
    }

    public class UserService : IUserService
    {
        private readonly IPrincipal principal;

        public UserService(IPrincipal principal)
        {
            this.principal = principal;
        }

        public Task<IUserService.User> GetUser()
        {
            if (principal != null && principal.Identity.IsAuthenticated)
            {
                return Task.FromResult(new IUserService.User()
                {
                    UserId = principal.Identity.Name,
                    UserName = principal.Identity.Name
                });
            }

            return Task.FromResult(new IUserService.User()
            {
                UserId = "user",
                UserName = "User"
            });
        }
    }

    public class RoutesService : IRoutesService
    {
        private readonly UrlHelper url;

        public RoutesService(UrlHelper url)
        {
            this.url = url;
        }

        public Task<string> GetServerPageUrl()
        {
            return Task.FromResult(url.Action("ServerSide", "Samples"));
        }

        public Task<string> GetClientPageUrl()
        {
            return Task.FromResult(url.Action("ClientSide", "Samples"));
        }

        public Task<string> GetPostMessageApiUrl()
        {
            return Task.FromResult(url.Action("PostMessage", "Samples"));
        }

        public Task<string> GetCustomElementPageUrl()
        {
            return Task.FromResult(url.Action("CustomElement", "Samples"));
        }

        public Task<string> GetLoadMessagesApi()
        {
            return Task.FromResult(url.Action("GetMessages", "Samples"));
        }
    }
}
