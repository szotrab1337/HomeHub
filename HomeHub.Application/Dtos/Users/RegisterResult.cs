namespace HomeHub.Application.Dtos.Users
{
    public record RegisterResult(
        bool Success,
        string? ErrorMessage = null,
        IEnumerable<string>? Errors = null
    );
}