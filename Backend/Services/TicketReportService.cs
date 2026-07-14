
using Microsoft.EntityFrameworkCore;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public class TicketReportService : ITicketReportService 
    {
        private readonly TicketDbContext _dbContext;

        public TicketReportService(TicketDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    
        public async Task<TicketReportDTO> GetTicketReportDTO()
        {


            var results = await _dbContext.Tickets
        .OrderByDescending(ticket => ticket.CreatedDate)
        .ThenByDescending(ticket => ticket.Priority)
        .Select(ticket => new TicketRowDTO
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedDate = ticket.CreatedDate,
            AssignedToUserId = ticket.AssignedToUserId,
            AssignedToUserName = ticket.AssignedToUser == null ? null : ticket.AssignedToUser.Name
        }).ToListAsync();


            TicketReportDTO returnDTO = new TicketReportDTO
            {
                ReportTitle = "Ticket Summary Report",
                GeneratedAt = DateTime.Now,
                TicketRows = results

            };


            return returnDTO;
        }

        public async Task<List<TechnicianWorkloadRowDTO>> GetTechnicianWorkloadReport()
        {
            return await _dbContext.Users
                .Where(user => user.Role == UserRole.Technician)
                .Select(user => new TechnicianWorkloadRowDTO
                {
                    TechnicianId = user.Id,
                    TechnicianName = user.Name,

                    TotalTickets = user.AssignedTickets == null
                        ? 0
                        : user.AssignedTickets.Count,

                    OpenTickets = user.AssignedTickets == null
                        ? 0
                        : user.AssignedTickets.Count(ticket => ticket.Status == TicketStatus.Open),

                    InProgressTickets = user.AssignedTickets == null
                        ? 0
                        : user.AssignedTickets.Count(ticket => ticket.Status == TicketStatus.InProgress),

                    ResolvedTickets = user.AssignedTickets == null
                        ? 0
                        : user.AssignedTickets.Count(ticket => ticket.Status == TicketStatus.Resolved),

                    ClosedTickets = user.AssignedTickets == null
                        ? 0
                        : user.AssignedTickets.Count(ticket => ticket.Status == TicketStatus.Closed)
                })
                .ToListAsync();
        }



    }
}
