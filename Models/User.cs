using System.ComponentModel.DataAnnotations.Schema;
namespace Ticket_API.Models
{
    public class User
    {
         public int Id { get; set; }
         public string Name { get; set; } = string.Empty;
         public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;





        [InverseProperty("CreatedByUser")]
        public List<Ticket>? CreatedTickets { get; set; } = new List<Ticket>();

        [InverseProperty("AssignedToUser")]
        public List<Ticket>? AssignedTickets { get; set; } = new List<Ticket>();

    }

    public enum UserRole
    {
        User,
        Technician,
        Admin
    }
}
