namespace Ticket_API.DTO
{
    // This class will allow users with appropriate authorization to manually assign Tickets to specific Users
    public class TicketAssignDTO
    {
        public int AssignedToUserId { get; set; }
    }
}
