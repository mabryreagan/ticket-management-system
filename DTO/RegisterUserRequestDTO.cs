using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class RegisterUserRequestDTO
    {
       
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            
        
    }
}
