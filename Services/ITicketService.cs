using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public interface ITicketService
    {
        Task<List<TicketResponseDTO>> GetTickets();
        Task<TicketResponseDTO?> GetTicketById(int id);
        Task<TicketResponseDTO> InsertTicket(CreateTicketDTO ticket);
     
        Task<bool> DeleteTicket(int id);

        Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority);

        Task<TicketResponseDTO?> UpdateTicketStatus(int id, UpdateTicketStatusDTO dto);

        Task<TicketResponseDTO?> AssignTicket(int id, AssignTicketDTO dto);

        Task<TicketResponseDTO?> AdminUpdateTicket(int id, AdminUpdateTicketDTO dto);

    }
}
