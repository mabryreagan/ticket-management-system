using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        TicketDbContext _dbContext;

        public TicketsController(TicketDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        
        [HttpGet]
        public async Task<IActionResult> GetTickets()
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
            
            return Ok(result);
            
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var ticket = await _dbContext.Tickets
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

                
            if(ticket == null)
            {
                return NotFound();
            }

            return Ok(ticket);

        }


        [HttpPost]
        public async Task<IActionResult> InsertTicket(CreateTicketDTO ticket)
        {

            Ticket newTicket = new Ticket
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                CreatedByUserId = ticket.CreatedByUserId,
                AssignedToUserId =ticket.AssignedToUserId
            };

            await _dbContext.Tickets.AddAsync(newTicket);
            await _dbContext.SaveChangesAsync();
            
            return Ok(newTicket);
        }





        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, UpdateTicketDTO _ticket)
        {
            var result = await _dbContext.Tickets
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            if (result == null)
            {
                return NotFound();
            }

            result.Title = _ticket.Title ?? result.Title;
            result.Description = _ticket.Description ?? result.Description;
            result.Status = _ticket.Status?? result.Status;
            result.Priority = _ticket.Priority ?? result.Priority;

            await _dbContext.SaveChangesAsync();

            return Ok(result);
        }





        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            Ticket? ticket = await _dbContext.Tickets
                .Where(t => t.Id == id)
                .FirstOrDefaultAsync();

            if (ticket == null)
            {
                return NotFound();
            }

            _dbContext.Tickets.Remove(ticket);
            await _dbContext.SaveChangesAsync();

            return Ok();
        }


    }
}
