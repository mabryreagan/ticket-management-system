using Ticket_API.DTO;

namespace Ticket_API.Services
{
    public interface ITicketReportService
    {
        //methods

        Task<TicketReportDTO> GetTicketReportDTO();

        Task<List<TechnicianWorkloadRowDTO>> GetTechnicianWorkloadReport();
    }
    
    
}
