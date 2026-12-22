using System.Threading.Tasks;

public interface IRoutesService
{
    Task<string> GetServerPageUrl();
    Task<string> GetClientPageUrl();
    Task<string> GetCustomElementPageUrl();
    Task<string> GetPostMessageApiUrl();
    Task<string> GetLoadMessagesApi();
}
