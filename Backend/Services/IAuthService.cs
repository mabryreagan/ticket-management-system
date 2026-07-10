using Ticket_API.DTO;

namespace Ticket_API.Services
{
    public interface IAuthService
    {

        Task<UserRegisterResponseDTO?>  RegisterUser(UserRegisterRequestDTO request);
        Task<UserLoginResponseDTO?> LoginUser(UserLoginRequestDTO request);

    }
}
