using System.ComponentModel.DataAnnotations;
using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class TicketCreateDTO
    {

        
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [EnumDataType(typeof(TicketSeverity))]
        public TicketSeverity Priority { get; set; } = TicketSeverity.Low;

  
    }


}

