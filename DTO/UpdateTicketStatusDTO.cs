using Ticket_API.Models;

namespace Ticket_API.DTO
{
    // This will be used by techs to update between Open, In Progrees, Resolved, Closed. 
    public class UpdateTicketStatusDTO
    {
        public TicketStatus Status { get; set; }
    }
}
