using System.ComponentModel.DataAnnotations;

namespace Ticket_API.DTO
{
    public class UserLoginRequestDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
            
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
