using Ticket_API.DTO;

namespace Ticket_API.Services
{
    public interface IAuthService
    {

        Task<UserResponseDTO?>  RegisterUser(RegisterUserRequestDTO request);
        Task<UserResponseDTO?> LoginUser(UserLoginRequestDTO request);

    }
}
