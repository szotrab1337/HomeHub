using HomeHub.Application.Models;

namespace HomeHub.Application.Interfaces
{
    public interface ICurrentUserService
    {
        Task<CurrentUser> GetCurrentUser();
        bool HasAllClaims(params string[] claimTypes);
        bool HasAnyClaim(params string[] claimTypes);
        bool IsInClaim(string claimType);
    }
}