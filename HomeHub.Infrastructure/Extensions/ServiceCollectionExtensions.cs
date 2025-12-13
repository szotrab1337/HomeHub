using HomeHub.Application.Interfaces;
using HomeHub.Infrastructure.Persistence;
using HomeHub.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HomeHub.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        extension(IServiceCollection services)
        {
            public void AddInfrastructure(IConfiguration configuration)
            {
                services.AddDbContextFactory<HomeHubDbContext>(options =>
                {
                    options.UseSqlServer(configuration.GetConnectionString("HomeHubDb"));
                });

                services.AddScoped<IAuthenticationService, AuthenticationService>();
                services.AddScoped<IUserManagementService, UserManagementService>();
            }
        }
    }
}