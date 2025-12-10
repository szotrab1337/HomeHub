namespace HomeHub.Application.Dtos
{
    public record LoginResult(
        bool Success,
        string? ErrorMessage = null,
        bool IsLockedOut = false
    );
}