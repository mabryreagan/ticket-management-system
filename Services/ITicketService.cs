using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public interface ITicketService
    {
        Task<List<TicketResponseDTO>> GetTickets();
        Task<TicketResponseDTO?> GetTicketById(int id);
        
        Task<TicketResponseDTO> InsertTicket(TicketCreateDTO ticket,int currentUserId);
     
        Task<bool> DeleteTicket(int id);

        Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority);

        Task<TicketResponseDTO?> UpdateTicketStatus(int id, TicketUpdateStatusDTO dto, int currentUserId, bool isAdmin);

        Task<TicketResponseDTO?> AssignTicket(int id, TicketAssignDTO dto);

        Task<TicketResponseDTO?> UpdateTicketAdmin(int id, TicketAdminUpdateDTO dto);

    }
}
