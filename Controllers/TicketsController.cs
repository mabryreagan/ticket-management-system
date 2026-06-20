using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;

namespace Ticket_API.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
     
        private readonly ITicketService _ticketService;

        public TicketsController(ITicketService tkServices)
        {
           
            _ticketService = tkServices;
        }


        
        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {

            var result = await _ticketService.GetTickets();
            return Ok(result);
            
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {

            var ticketResponseDTO = await _ticketService.GetTicketById(id);

            if(ticketResponseDTO == null)
            {
                return NotFound();
            }

            return Ok(ticketResponseDTO);

        }


        [HttpPost]
        public async Task<IActionResult> InsertTicket(CreateTicketDTO ticket)
        {
           var response = await _ticketService.InsertTicket(ticket);

            return Ok(response);
        }






        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTicket(int id, UpdateTicketDTO ticket)
        {
            var response = await _ticketService.UpdateTicket(id, ticket);
            if(response == null)
                return NotFound();
            return Ok(response);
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
