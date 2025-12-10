namespace HomeHub.Application.Dtos
{
    public record RegisterRequest(
        string UserName,
        string Password,
        string Name,
        string Surname
    );
}