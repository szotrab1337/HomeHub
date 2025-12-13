using HomeHub.Application.Dtos.Users;
using HomeHub.Application.Interfaces;
using HomeHub.Infrastructure.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HomeHub.Infrastructure.Services
{
    public class UserManagementService(
        UserManager<ApplicationUser> userManager,
        IUserStore<ApplicationUser> userStore,
        ILogger<UserManagementService> logger) : IUserManagementService
    {
        private readonly ILogger<UserManagementService> _logger = logger;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IUserStore<ApplicationUser> _userStore = userStore;

        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.OrderBy(u => u.UserName).ToListAsync();

            var userDtos = new List<UserDto>();
            foreach (var user in users)
            {
                var claims = await _userManager.GetClaimsAsync(user);
                userDtos.Add(new UserDto(
                    user.Id,
                    user.UserName ?? "",
                    user.Name,
                    user.Surname,
                    await _userManager.IsLockedOutAsync(user),
                    claims.Select(c => $"{c.Type}: {c.Value}"),
                    user.LockoutEnd == null || user.LockoutEnd < DateTime.Now
                ));
            }

            return userDtos;
        }
    }
}