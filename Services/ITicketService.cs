using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public interface ITicketService
    {
        Task<List<TicketResponseDTO>> GetTickets();
        Task<TicketResponseDTO?> GetTicketById(int id);
        Task<TicketResponseDTO> InsertTicket(CreateTicketDTO ticket);
        Task<TicketResponseDTO?> UpdateTicket(int id, UpdateTicketDTO ticket);
        Task<bool> DeleteTicket(int id);

        //Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority);


    }
}
