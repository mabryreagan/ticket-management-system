namespace Ticket_API.DTO
{
    public class TechnicianWorkloadRowDTO
    {
        public int TechnicianId { get; set; }
        public string TechnicianName { get; set; } = string.Empty;

        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }

    }
}
