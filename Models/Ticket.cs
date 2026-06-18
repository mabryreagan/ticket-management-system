using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_API.Models
{
    public class Ticket
    {
        public int Id {  get; set; }

        public string Title { get; set; }  = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public TicketSeverity Priority { get; set; } = TicketSeverity.Low;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

       

        public int? CreatedByUserId { get; set; }

        [ForeignKey("CreatedByUserId")]
        public User? CreatedByUser { get; set; }

        public int? AssignedToUserId { get; set; }

        [ForeignKey("AssignedToUserId")]
        public User? AssignedToUser { get; set; }



    }


    public enum TicketSeverity
    {
        Low,
        Medium,
        High,
        Critical
    }

    public enum TicketStatus
    {
        Open,
        InProgress,
        Resolved,
        Closed
    }
}
