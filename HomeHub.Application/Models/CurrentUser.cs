namespace HomeHub.Application.Models
{
    public sealed record CurrentUser
    {
        public int Id { get; init; }
        public string UserName { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string Surname { get; init; } = string.Empty;
        public bool IsAuthenticated { get; init; }
        public IEnumerable<string> Claims { get; init; } = [];
    
        public string FullName => $"{Name} {Surname}";
        public string Initials => $"{Name.FirstOrDefault()}{Surname.FirstOrDefault()}".ToUpper();

        public static CurrentUser Anonymous => new()
        {
            IsAuthenticated = false
        };
    }
}