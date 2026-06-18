using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using Ticket_API.Data;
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

            var query = _dbContext.Tickets;
            var result = await query.ToListAsync();
            return Ok(result);
            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            IQueryable<Ticket> query = _dbContext.Tickets.Where(x => x.Id == id);
            var result = await query.FirstOrDefaultAsync();

           return result == null ? NotFound() :  Ok(result);

        }

        [HttpPost]
        public async Task<IActionResult> InsertTicket(Ticket ticket)
        {
            _dbContext.Tickets.Add(ticket);
            await _dbContext.SaveChangesAsync();

            return Ok(ticket);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, Ticket _ticket)
        {
            var query = _dbContext.Tickets.Where(x => x.Id == id);
            var result = await query.FirstOrDefaultAsync();

            if (result == null)
            {
                return NotFound();
            }

            result.Title = _ticket.Title ?? result.Title;
            result.Description = _ticket.Description ?? result.Description;
            result.Status = _ticket.Status;
            result.Priority = _ticket.Priority;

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
