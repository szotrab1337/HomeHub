namespace HomeHub.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public required string UserName { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }

        public string FullName => $"{Name} {Surname}";
    }
}