namespace HomeHub.Application.Dtos.Authentication
{
    public record LoginResult(
        bool Success,
        string? ErrorMessage = null,
        bool IsLockedOut = false
    );
}