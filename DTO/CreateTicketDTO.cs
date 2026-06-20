using System.ComponentModel.DataAnnotations;
using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class CreateTicketDTO
    {

        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public TicketSeverity Priority { get; set; } = TicketSeverity.Low;

        public int? CreatedByUserId { get; set; }

        public int? AssignedToUserId { get; set; }
    }


}

