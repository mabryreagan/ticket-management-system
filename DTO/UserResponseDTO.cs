using System.ComponentModel.DataAnnotations;
using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class UserResponseDTO
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Email { get; set; } = string.Empty;
        
        public UserRole Role { get; set; }
    }
}
