using Ticket_API.DTO;

namespace Ticket_API.Services
{
    public interface IUserService
    {
        Task<List<UserResponseDTO>> GetUsers();
        Task<UserResponseDTO?> GetUserById(int id);
        Task<UserResponseDTO?> UpdateUserRole(int id, UserUpdateRoleDTO request);
        Task<bool> DeleteUser(int id);
    }
}

