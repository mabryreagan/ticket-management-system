
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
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

        public async Task<List<TicketResponseDTO>> GetTickets(int currentUserId, UserRole currentUserRole)
        {


            IQueryable<Ticket> query = _dbContext.Tickets.AsQueryable();


            if (currentUserRole == UserRole.User)
            {
                query = query.Where(ticket =>
                    ticket.CreatedByUserId == currentUserId);
            }
            else if (currentUserRole == UserRole.Technician)
            {
                query = query.Where(ticket =>
                    ticket.AssignedToUserId == currentUserId);
            }
            else if (currentUserRole != UserRole.Admin) // return empty list if user role is not user,tech, or admin
            {
                return new List<TicketResponseDTO>();
            }

            return await query
            .OrderByDescending(ticket => ticket.CreatedDate)
             .Select(ticket => new TicketResponseDTO
                 {
                 Id = ticket.Id,
                 Title = ticket.Title,
                 Description = ticket.Description,
                 CreatedDate = ticket.CreatedDate,
                 Priority = ticket.Priority,
                 Status = ticket.Status,
                 CreatedByUserId = ticket.CreatedByUserId,
                
                 AssignedToUserId = ticket.AssignedToUserId,
                
                 })
                .ToListAsync();
        }





        public async Task<TicketResponseDTO?> GetTicketById(int id, int currentUserId,UserRole currentUserRole)
        {

            IQueryable<Ticket> query = _dbContext.Tickets.AsQueryable();


            if (currentUserRole == UserRole.User)
            {
                query = query.Where(ticket =>
                    ticket.CreatedByUserId == currentUserId);
            }
            else if (currentUserRole == UserRole.Technician)
            {
                query = query.Where(ticket =>
                    ticket.AssignedToUserId == currentUserId);
            }
            else if (currentUserRole != UserRole.Admin) // return empty list if user role is not user,tech, or admin
            {
                return null;
            }

            var ticketDTO = await query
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
                   AssignedToUserId = t.AssignedToUserId,
                   AssignedToUserName = t.AssignedToUser == null ? null : t.AssignedToUser.Name,
                    CreatedByUserName = t.CreatedByUser == null ? null : t.CreatedByUser.Name
               }).FirstOrDefaultAsync();

            return ticketDTO;

        }





        public async Task<TicketResponseDTO> InsertTicket(TicketCreateDTO request, int currentUserId)
        {
          
            Ticket newTicket = new Ticket
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                CreatedByUserId = currentUserId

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






        public async Task<List<TicketResponseDTO>> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority, int currentUserId, UserRole currentUserRole)
        {
            var query = _dbContext.Tickets.AsQueryable();


            if (currentUserRole == UserRole.User)
            {
                query = query.Where(ticket =>
                    ticket.CreatedByUserId == currentUserId);
            }
            else if (currentUserRole == UserRole.Technician)
            {
                query = query.Where(ticket =>
                    ticket.AssignedToUserId == currentUserId);
            }
            else if (currentUserRole != UserRole.Admin)
            {
                return new List<TicketResponseDTO>();
            }
            

            if (status != null)
            {
                query = query.Where(ticket => ticket.Status == status);
            }

            if (priority != null)
            {
                query = query.Where(ticket => ticket.Priority == priority);
            }

            List<Ticket> tickets = await query.ToListAsync();


            if (!string.IsNullOrWhiteSpace(term))
            {
                string[] searchTerms = term
                    .ToLower()
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                tickets = tickets.Where(ticket =>
                    searchTerms.Any(searchTerm =>
                        ticket.Title.ToLower().Contains(searchTerm) ||
                        ticket.Description.ToLower().Contains(searchTerm)))
                   .ToList();
            }

            return tickets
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
                }).ToList();
                
        }





        // Both techs and admis can update status
        public async Task<TicketResponseDTO?> UpdateTicketStatus(int id, TicketUpdateStatusDTO dto, int currentUserId, bool isAdmin)
        {
            var ticket = await _dbContext.Tickets
                .Where(t => t.Id == id).FirstOrDefaultAsync();

            if (ticket == null) 
            {
                return null;
            }

            if (!isAdmin && ticket.AssignedToUserId != currentUserId)
            {
                return null;
            }

            ticket.Status = dto.Status;
            
            await _dbContext.SaveChangesAsync();

             TicketResponseDTO response = new TicketResponseDTO
            {
                    Id = ticket.Id,
                    Title = ticket.Title,
                    Description = ticket.Description, 
                    CreatedDate = ticket.CreatedDate,
                    Priority = ticket.Priority,
                    Status = ticket.Status,
                    CreatedByUserId = ticket.CreatedByUserId,
                    AssignedToUserId= ticket.AssignedToUserId

            };

            return response;


        }







        // only Admis can assign tickets
        public async Task<TicketResponseDTO?> AssignTicket(int id, TicketAssignDTO dto)
        {
            Ticket? ticket = await _dbContext.Tickets
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            if (ticket == null)
            {
                return null;
            }

            if(ticket.Status == TicketStatus.Closed) //ensure ticket hasnt been closed
            {
                return null;
            }

            // Check if technition exists
            bool technicianExists = await _dbContext.Users
            .AnyAsync(user =>
             user.Id == dto.AssignedToUserId &&
             user.Role == UserRole.Technician);

            if (!technicianExists)
            {
                return null;
            }

            //Assign to technition
            ticket.AssignedToUserId = dto.AssignedToUserId;

            await _dbContext.SaveChangesAsync();

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Tickets
                .Where(ticket => ticket.Id == id)
                .Select(ticket => new TicketResponseDTO
                {
                    Id = ticket.Id,
                    Title = ticket.Title,
                    Description = ticket.Description,
                    CreatedDate = ticket.CreatedDate,
                    Priority = ticket.Priority,
                    Status = ticket.Status,
                    CreatedByUserId = ticket.CreatedByUserId,
                    CreatedByUserName = ticket.CreatedByUser == null ? null : ticket.CreatedByUser.Name,
                    AssignedToUserId = ticket.AssignedToUserId,
                    AssignedToUserName = ticket.AssignedToUser == null ? null : ticket.AssignedToUser.Name
                })
                .FirstOrDefaultAsync();
        }





        // allows admins to update all but the ticket id, DateTime it was created, and User id that created the ticket.
        public async Task<TicketResponseDTO?> UpdateTicketAdmin(int id, TicketAdminUpdateDTO dto)
        {
            Ticket? ticket = await _dbContext.Tickets
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            
            if (ticket == null)
            {
                return null;
            }

           
            if (dto.AssignedToUserId != null) // check if ticket is being reassigned to another tech.
            {
                if (ticket.Status == TicketStatus.Closed) // ensure ticket has not been closed before trying to reasign.
                {
                    return null;
                }

                bool technicianExists = await _dbContext.Users  // check if assignment is to a tech/tech exists
                    .AnyAsync(user =>
                        user.Id == dto.AssignedToUserId.Value &&
                        user.Role == UserRole.Technician);

                if (!technicianExists)
                {
                    return null;
                }
            }

           

            ticket.Title = dto.Title ?? ticket.Title;
            ticket.Description = dto.Description ?? ticket.Description;
            ticket.Priority = dto.Priority ?? ticket.Priority;
            ticket.Status = dto.Status ?? ticket.Status;
            ticket.AssignedToUserId = dto.AssignedToUserId ?? ticket.AssignedToUserId;

            await _dbContext.SaveChangesAsync();

            TicketResponseDTO response = new TicketResponseDTO
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                CreatedDate = ticket.CreatedDate,
                Priority = ticket.Priority,
                Status = ticket.Status,
                CreatedByUserId = ticket.CreatedByUserId,
                AssignedToUserId = ticket.AssignedToUserId
            };

            return response;
        }


    



    }
}
