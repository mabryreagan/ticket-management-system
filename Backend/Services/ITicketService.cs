using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public interface ITicketService
    {
        Task<List<TicketResponseDTO>> GetTickets(int id,UserRole role);
        Task<TicketResponseDTO?> GetTicketById(int id , int userId, UserRole role);
        
        Task<TicketResponseDTO> InsertTicket(TicketCreateDTO ticket,int currentUserId);
     
        Task<bool> DeleteTicket(int id);

        Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority, int id, UserRole role, bool? isAssigned);

        Task<TicketResponseDTO?> UpdateTicketStatus(int id, TicketUpdateStatusDTO dto, int currentUserId, bool isAdmin);

        Task<TicketResponseDTO?> AssignTicket(int id, TicketAssignDTO dto);

        Task<TicketResponseDTO?> UpdateTicketAdmin(int id, TicketAdminUpdateDTO dto);

    }
}
