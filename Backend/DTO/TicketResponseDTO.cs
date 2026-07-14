using Ticket_API.Models;

namespace Ticket_API.DTO
{
    public class TicketResponseDTO
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public TicketSeverity Priority { get; set; }

        public TicketStatus Status { get; set; }

        public int? CreatedByUserId { get; set; }

        public string? CreatedByUserName { get; set; }

        public int? AssignedToUserId { get; set; }

        public string? AssignedToUserName { get; set; }

    }
}
