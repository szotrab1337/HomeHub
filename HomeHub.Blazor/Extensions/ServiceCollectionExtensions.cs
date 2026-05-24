using HomeHub.Blazor.Components.Account;
using HomeHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using MudBlazor.Services;
using ApplicationUser = HomeHub.Infrastructure.Authorization.ApplicationUser;

namespace HomeHub.Blazor.Extensions
{
    public static class ServiceCollectionExtensions
    {
        extension(IServiceCollection services)
        {
            public void AddBlazor()
            {
                services.AddMudServices();

                services.AddRazorComponents()
                    .AddInteractiveServerComponents();

                services.AddIdentityCore<ApplicationUser>(options =>
                    {
                        options.SignIn.RequireConfirmedAccount = false;
                        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
                        options.Password.RequireNonAlphanumeric = false;
                        options.Password.RequireUppercase = false;
                        options.Password.RequireDigit = false;
                        options.Password.RequiredLength = 6;
                    })
                    .AddEntityFrameworkStores<HomeHubDbContext>()
                    .AddSignInManager()
                    .AddDefaultTokenProviders();

                services.AddDevExpressBlazor();
                services.AddCascadingAuthenticationState();
                services.AddScoped<IdentityRedirectManager>();
                services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

                services.AddAuthentication(options =>
                    {
                        options.DefaultScheme = IdentityConstants.ApplicationScheme;
                        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                    })
                    .AddIdentityCookies();
            }
        }
    }
}