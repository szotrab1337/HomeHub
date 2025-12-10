using HomeHub.Infrastructure.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HomeHub.Blazor.Components.Account
{
    internal static class IdentityComponentsEndpointRouteBuilderExtensions
    {
        public static IEndpointConventionBuilder MapAdditionalIdentityEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            var accountGroup = endpoints.MapGroup("/Account");

            accountGroup.MapPost("/Logout", async (
                    HttpContext context,
                    [FromServices] SignInManager<ApplicationUser> signInManager) =>
                {
                    await signInManager.SignOutAsync();

                    var returnUrl = context.Request.Form["returnUrl"].FirstOrDefault()
                                    ?? context.Request.Query["returnUrl"].FirstOrDefault()
                                    ?? "/";

                    return TypedResults.LocalRedirect($"~/{returnUrl.TrimStart('/')}");
                })
                .RequireAuthorization();

            return accountGroup;
        }
    }
}