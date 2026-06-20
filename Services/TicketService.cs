using Microsoft.EntityFrameworkCore;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Services
{
    public class TicketService : ITicketService
    {

        private readonly TicketDbContext _dbContext;

        public TicketService(TicketDbContext ticketDbContext)
        {
            _dbContext = ticketDbContext;

        }

        public async Task<List<TicketResponseDTO>> GetTickets()
        {
            var result = await _dbContext.Tickets
                .Select(t => new TicketResponseDTO
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    CreatedDate = t.CreatedDate,
                    Priority = t.Priority,
                    Status = t.Status,
                    CreatedByUserId = t.CreatedByUserId,
                    AssignedToUserId = t.AssignedToUserId
                }).ToListAsync();

            return result;
        }



        public async Task<TicketResponseDTO?> GetTicketById(int id)
        {
            var ticketDTO = await _dbContext.Tickets
               .Where(t => t.Id == id)
               .Select(t => new TicketResponseDTO
               {
                   Id = t.Id,
                   Title = t.Title,
                   Description = t.Description,
                   CreatedDate = t.CreatedDate,
                   Priority = t.Priority,
                   Status = t.Status,
                   CreatedByUserId = t.CreatedByUserId,
                   AssignedToUserId = t.AssignedToUserId
               }).FirstOrDefaultAsync();

            return ticketDTO;

        }

        public async Task<TicketResponseDTO> InsertTicket(CreateTicketDTO ticket)
        {
            Ticket newTicket = new Ticket
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                CreatedByUserId = ticket.CreatedByUserId,
                AssignedToUserId = ticket.AssignedToUserId
            };

            await _dbContext.Tickets.AddAsync(newTicket);
            await _dbContext.SaveChangesAsync();

            TicketResponseDTO response = new TicketResponseDTO
            {
                Id = newTicket.Id,
                Title = newTicket.Title,
                Description = newTicket.Description,
                CreatedDate = newTicket.CreatedDate,
                Priority = newTicket.Priority,
                Status = newTicket.Status,
                CreatedByUserId = newTicket.CreatedByUserId,
                AssignedToUserId = newTicket.AssignedToUserId
            };


            return response;

        }

        public async Task<TicketResponseDTO?> UpdateTicket(int id, UpdateTicketDTO ticket)
        {
            Ticket? result = await _dbContext.Tickets
            .Where(t => t.Id == id)
            .FirstOrDefaultAsync();

            if (result == null)
            {
                return null;
            }

            result.Title = ticket.Title ?? result.Title;
            result.Description = ticket.Description ?? result.Description;
            result.Status = ticket.Status ?? result.Status;
            result.Priority = ticket.Priority ?? result.Priority;
            result.AssignedToUserId = ticket.AssignedToUserId ?? result.AssignedToUserId;

            await _dbContext.SaveChangesAsync();

            TicketResponseDTO response = new TicketResponseDTO
            {
                Id = result.Id,
                Title = result.Title,
                Description = result.Description,
                CreatedDate = result.CreatedDate,
                Priority = result.Priority,
                Status = result.Status,
                CreatedByUserId = result.CreatedByUserId,
                AssignedToUserId = result.AssignedToUserId
            };

            return response;

        }


        public async Task<bool> DeleteTicket(int id)
        {
            Ticket? ticket = await _dbContext.Tickets
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            if (ticket == null)
            {
                return false; 
            }

            _dbContext.Tickets.Remove(ticket);
            await _dbContext.SaveChangesAsync();

            return true;

        }

        public async Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority)
        {
            var query = _dbContext.Tickets.AsQueryable();

            

            if (!string.IsNullOrWhiteSpace(term))
            {
                string[] searchTerms = term
                    .ToLower()
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                query = query.Where(ticket =>
                    searchTerms.Any(searchTerm =>
                        ticket.Title.ToLower().Contains(searchTerm) ||
                        ticket.Description.ToLower().Contains(searchTerm)));
            }

            if (status != null)
            {
                query = query.Where(ticket => ticket.Status == status);
            }

            if (priority != null)
            {
                query = query.Where(ticket => ticket.Priority == priority);
            }

            return await query
                .Select(ticket => new TicketResponseDTO
                {
                    Id = ticket.Id,
                    Title = ticket.Title,
                    Description = ticket.Description,
                    CreatedDate = ticket.CreatedDate,
                    Priority = ticket.Priority,
                    Status = ticket.Status,
                    CreatedByUserId = ticket.CreatedByUserId,
                    AssignedToUserId = ticket.AssignedToUserId
                })
                .ToListAsync();
        }


    }
}
