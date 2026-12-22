using System.Threading.Tasks;

public interface IUserService
{
    public class User
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    Task<User> GetUser();
}
