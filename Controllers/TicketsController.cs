using Microsoft.AspNetCore.Mvc;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;
using Microsoft.AspNetCore.Authorization;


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


        // ENDPOINTS


        [HttpGet]
        public async Task<IActionResult> GetTickets()
        {

            var result = await _ticketService.GetTickets();
            return Ok(result);
            
        }



        [HttpGet("search")]
        public async Task<IActionResult> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority)
        {
            var result = await _ticketService.SearchTickets(term, status, priority);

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



        [Authorize]
        [HttpPost]
        public async Task<IActionResult> InsertTicket(TicketCreateDTO ticket)
        {
           var response = await _ticketService.InsertTicket(ticket);

            return Ok(response);
        }





        [Authorize(Roles ="Technician,Admin")]
        [HttpPatch("{id}/status")] //For techs to upddate
        public async Task<IActionResult> UpdateTicketStatus(int id, TicketUpdateStatusDTO statusDTO)
        {

           var response = await _ticketService.UpdateTicketStatus(id, statusDTO);

            if(response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }


        [Authorize(Roles ="Admin")]
        [HttpPatch("{id}/assign")] // Allows Admis to assign specific tickets to specifit techs.
        public async Task<IActionResult> AssignTicket(int id, TicketAssignDTO assignTicketDTO)
        {
            var response = await _ticketService.AssignTicket(id, assignTicketDTO);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }



        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/admin")]
        public async Task<IActionResult> AdminUpdateTicket(int id, TicketAdminUpdateDTO dto)
        {
            var response = await _ticketService.UpdateTicketAdmin(id, dto);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [Authorize(Roles ="Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var result = await _ticketService.DeleteTicket(id);

            if (result)
            {
                return Ok();
            }

            return NotFound();
        }
    }
}
