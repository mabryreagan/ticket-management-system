using System.ComponentModel.DataAnnotations;
using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class TicketAdminUpdateDTO
    {
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }
        public TicketSeverity? Priority { get; set; }
        public TicketStatus? Status { get; set; }
        public int? AssignedToUserId { get; set; } = null;
    }
}
