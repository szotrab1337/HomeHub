namespace HomeHub.Application.Dtos
{
    public record RegisterResult(
        bool Success,
        string? ErrorMessage = null,
        IEnumerable<string>? Errors = null
    );
}