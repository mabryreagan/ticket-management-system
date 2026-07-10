namespace Ticket_API.DTO
{
    public class TicketReportDTO
    {
       
        public string ReportTitle { get; set; } = string.Empty;

        public DateTime GeneratedAt { get; set; }

        public List<TicketRowDTO> TicketRows { get; set; } = new List<TicketRowDTO>();


    }
}
