



using Microsoft.EntityFrameworkCore;
using Ticket_API.Data;
using Ticket_API.DTO;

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
            .OrderByDescending(ticket => ticket.Priority)
            .ThenByDescending(ticket => ticket.CreatedDate)
            .Select(ticket => new TicketRowDTO
            {
                Id = ticket.Id,
             Title = ticket.Title,
             Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedDate = ticket.CreatedDate,
             })
             .ToListAsync();


            TicketReportDTO returnDTO = new TicketReportDTO
            {
                ReportTitle = "Ticket Summary Report",
                GeneratedAt = DateTime.Now,
                TicketRows = results

            };


            return returnDTO;
        }
    
    
    }
}
