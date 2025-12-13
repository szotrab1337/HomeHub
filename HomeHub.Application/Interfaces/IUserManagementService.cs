using HomeHub.Application.Dtos.Users;

namespace HomeHub.Application.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserDto>> GetAllUsersAsync();
    }
}