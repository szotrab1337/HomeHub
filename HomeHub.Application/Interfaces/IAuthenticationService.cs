using HomeHub.Application.Dtos;

namespace HomeHub.Application.Interfaces
{
    public interface IAuthenticationService
    {
        Task<LoginResult> LoginAsync(string userName, string password, bool rememberMe);
        Task<RegisterResult> RegisterAsync(RegisterRequest request);
        Task LogoutAsync();
    }
}