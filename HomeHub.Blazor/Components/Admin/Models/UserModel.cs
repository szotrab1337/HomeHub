namespace HomeHub.Blazor.Components.Admin.Models
{
    public class UserModel
    {
        public int Id { get; init; }
        public string UserName { get; init; } = "";
        public string Name { get; init; } = "";
        public string Surname { get; init; } = "";
        public bool IsActive { get; init; }
        public bool IsLockedOut { get; init; }
        public IReadOnlyList<string> Claims { get; init; } = [];

        public string FullName => $"{Name} {Surname}";
        public string AccountStatus => IsActive ? "Aktywne" : "Wyłączone";
        public string LoginStatus => IsLockedOut ? "Zablokowane" : "Dozwolone";
    }
}