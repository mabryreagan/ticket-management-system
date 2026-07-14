using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class TicketRowDTO
    {
        

        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public TicketStatus Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public TicketSeverity Priority { get; set; }

        public int? AssignedToUserId { get; set; }
        public string? AssignedToUserName { get; set; }



    }
}

