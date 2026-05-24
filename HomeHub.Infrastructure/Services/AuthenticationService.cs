using System.Security.Claims;
using HomeHub.Application.Dtos.Authentication;
using HomeHub.Application.Dtos.Users;
using HomeHub.Application.Interfaces;
using HomeHub.Infrastructure.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace HomeHub.Infrastructure.Services
{
    public class AuthenticationService(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        IUserStore<ApplicationUser> userStore,
        ILogger<AuthenticationService> logger) : IAuthenticationService
    {
        private readonly ILogger<AuthenticationService> _logger = logger;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IUserStore<ApplicationUser> _userStore = userStore;

        public async Task<LoginResult> LoginAsync(string userName, string password, bool rememberMe)
        {
            // Find user
            var user = await _userManager.FindByNameAsync(userName);
            if (user is null)
            {
                _logger.LogWarning("Login attempt for non-existent user: {UserName}", userName);
                return new LoginResult(false, "Nieprawidłowe dane logowania");
            }

            // Check password and lockout
            var result = await _signInManager.CheckPasswordSignInAsync(user, password, true);

            if (result.Succeeded)
            {
                _logger.LogInformation("User {UserName} logged in successfully.", user.UserName);

                // Add custom claims
                var customClaims = new List<Claim>
                {
                    new("Name", user.Name),
                    new("Surname", user.Surname)
                };

                // Reset incorrect login attempts
                await _userManager.ResetAccessFailedCountAsync(user);

                // Log in user
                await _signInManager.SignInWithClaimsAsync(user, rememberMe, customClaims);

                return new LoginResult(true);
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account {UserName} is locked out.", user.UserName);
                return new LoginResult(false, IsLockedOut: true);
            }

            // Incorrect password
            _logger.LogWarning("Failed login attempt for user: {UserName}", user.UserName);
            return new LoginResult(false, "Nieprawidłowe dane logowania");
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out.");
        }

        //TODO: do usunięcia raczej, logika znajduje się już w UserManagementService
        public async Task<RegisterResult> RegisterAsync(
            string userName,
            string password,
            string name,
            string surname)
        {
            // Check if UserName is already taken
            var existingUser = await _userManager.FindByNameAsync(userName);
            if (existingUser is not null)
            {
                _logger.LogWarning("Registration attempt with existing username: {UserName}", userName);
                return new RegisterResult(false, "Użytkownik o podanej nazwie już istnieje");
            }

            // Create a new user
            var user = new ApplicationUser
            {
                Name = name,
                Surname = surname
            };

            // Set UserName
            await _userStore.SetUserNameAsync(user, userName, CancellationToken.None);

            // Create a new user
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                _logger.LogInformation("User {UserName} created successfully.", userName);

                // TODO: Tutaj trzeba dodać przypisywanie ról/claimów
                // await _userManager.AddToRoleAsync(user, "User");
                // await _userManager.AddClaimAsync(user, new Claim("AccountCreated", DateTime.UtcNow.ToString()));

                return new RegisterResult(true);
            }

            // Register failed
            var errors = result.Errors.Select(e => e.Description).ToList();
            _logger.LogWarning("Registration failed for {UserName}: {Errors}",
                userName, string.Join(", ", errors));

            return new RegisterResult(false, "Nie udało się utworzyć konta", errors);
        }
    }
}