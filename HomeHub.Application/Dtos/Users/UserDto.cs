namespace HomeHub.Application.Dtos.Users
{
    public record UserDto(
        int Id,
        string UserName,
        string Name,
        string Surname,
        bool IsLockedOut,
        IEnumerable<string> Claims,
        bool IsActive)
    {
        public string FullName => $"{Name} {Surname}";
    }
}