using HomeHub.Application.Dtos;
using HomeHub.Application.Dtos.Authentication;
using HomeHub.Application.Dtos.Users;

namespace HomeHub.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<LoginResult> LoginAsync(string userName, string password, bool rememberMe);
        Task LogoutAsync();
        Task<RegisterResult> RegisterAsync(string userName, string password, string name, string surname);
    }
}