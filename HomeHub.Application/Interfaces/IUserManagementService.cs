using HomeHub.Application.Dtos.Users;

namespace HomeHub.Application.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserDto>> GetAllUsers();
        Task<bool> CreateUser(string userName, string password, string name, string surname);
    }
}