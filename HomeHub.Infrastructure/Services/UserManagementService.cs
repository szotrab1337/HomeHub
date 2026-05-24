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
        ILogger<UserManagementService> logger) : IUserManagementService
    {
        private readonly ILogger<UserManagementService> _logger = logger;
        private readonly UserManager<ApplicationUser> _userManager = userManager;

        public async Task<List<UserDto>> GetAllUsers()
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

        //TODO: dodać lepsze zwracanie błędów i logowanie ich na UI
        public async Task<bool> CreateUser(string userName, string password, string name, string surname)
        {
            var user = new ApplicationUser
            {
                Name = name,
                Surname = surname,
                UserName = userName
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogWarning("Failed to create user '{UserName}': {Errors}", userName, errors);
                return false;
            }

            _logger.LogInformation("User '{UserName}' created successfully.", userName);
            return true;
        }
    }
}