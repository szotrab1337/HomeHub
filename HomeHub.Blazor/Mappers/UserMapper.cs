using HomeHub.Application.Dtos.Users;
using HomeHub.Blazor.Components.Admin.Models;

namespace HomeHub.Blazor.Mappers
{
    public static class UserMapper
    {
        public static List<UserModel> ToUserModels(this IEnumerable<UserDto> dtos)
        {
            return dtos.Select(ToUserModel).ToList();
        }

        public static UserModel ToUserModel(this UserDto dto)
        {
            return new UserModel
            {
                Id = dto.Id,
                UserName = dto.UserName,
                Name = dto.Name,
                Surname = dto.Surname,
                IsActive = dto.IsActive,
                IsLockedOut = dto.IsLockedOut,
                Claims = dto.Claims.ToList()
            };
        }
    }
}