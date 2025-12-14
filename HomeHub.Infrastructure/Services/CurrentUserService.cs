using System.Security.Claims;
using HomeHub.Application.Interfaces;
using HomeHub.Application.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace HomeHub.Infrastructure.Services
{
    public class CurrentUserService(AuthenticationStateProvider authenticationStateProvider) : ICurrentUserService
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;

        public async Task<CurrentUser> GetCurrentUser()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                return CurrentUser.Anonymous;
            }

            return new CurrentUser
            {
                IsAuthenticated = true,
                Id = GetClaimAsInt(user, ClaimTypes.NameIdentifier),
                UserName = GetClaim(user, ClaimTypes.Name) ?? "",
                Name = GetClaim(user, "Name") ?? "",
                Surname = GetClaim(user, "Surname") ?? "",
                Claims = user.Claims.Where(x => x.Issuer != "LOCAL AUTHORITY").Select(c => c.Type)
            };
        }

        public bool HasAllClaims(params string[] claimTypes)
        {
            var authState = _authenticationStateProvider.GetAuthenticationStateAsync().Result;
            return claimTypes.All(claimType =>
                authState.User.HasClaim(c => c.Type == claimType && c.Value == "true"));
        }

        public bool HasAnyClaim(params string[] claimTypes)
        {
            var authState = _authenticationStateProvider.GetAuthenticationStateAsync().Result;
            return claimTypes.Any(claimType =>
                authState.User.HasClaim(c => c.Type == claimType && c.Value == "true"));
        }

        public bool IsInClaim(string claimType)
        {
            var authState = _authenticationStateProvider.GetAuthenticationStateAsync().Result;
            return authState.User.HasClaim(c => c.Type == claimType && c.Value == "true");
        }

        private static string? GetClaim(ClaimsPrincipal user, string claimType)
        {
            return user.FindFirst(claimType)?.Value;
        }

        private static int GetClaimAsInt(ClaimsPrincipal user, string claimType)
        {
            var value = user.FindFirst(claimType)?.Value;
            return int.TryParse(value, out var result) ? result : 0;
        }
    }
}