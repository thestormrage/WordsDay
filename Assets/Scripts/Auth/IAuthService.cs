using System.Threading.Tasks;

public interface IAuthService
{
    string UserId { get; }
    Task AuthenticateAsync();
}