using System.ComponentModel.DataAnnotations;
using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class RegisterUserRequestDTO
    {


        
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
            
        
    }
}
