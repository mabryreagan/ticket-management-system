using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;


namespace Ticket_API.Controllers
{

    [Authorize]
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
            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string? roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            if (!Enum.TryParse(roleClaim, out UserRole currentUserRole))
            {
                return Unauthorized();
            }



            var result = await _ticketService.GetTickets(currentUserId,currentUserRole);
            return Ok(result);
            
        }



        [HttpGet("search")]
        public async Task<IActionResult> SearchTickets(string? term, TicketStatus? status, TicketSeverity? priority, bool? isAssigned)
        {
            if(!IsStatusValid(status))
            {
                return BadRequest("Invalid Status");
            }
            if (!IsPriorityValid(priority))
            {
                return BadRequest("Invalid Priority");
            }


            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string? roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if(!int.TryParse(idClaim, out int currentUserId)) { return Unauthorized(); }
            if(!Enum.TryParse(roleClaim, out UserRole currentUserRole)) { return Unauthorized(); }




            var result = await _ticketService.SearchTickets(term, status, priority, currentUserId, currentUserRole, isAssigned);

            return Ok(result);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {

            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string? roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            if(!Enum.TryParse(roleClaim, out UserRole currentUserRole))
            {
                return Unauthorized();
            }


            var ticketResponseDTO = await _ticketService.GetTicketById(id, currentUserId, currentUserRole);

            if(ticketResponseDTO == null)
            {
                return NotFound();
            }

            return Ok(ticketResponseDTO);

        }



       [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> CreateTicket(TicketCreateDTO ticket)
        {

           if (!IsPriorityValid(ticket.Priority))
            {
                return BadRequest("Invalid Priority");
            }

            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }
           var response = await _ticketService.InsertTicket(ticket, currentUserId);

            return Ok(response);
        }





        [Authorize(Roles ="Technician,Admin")]
        [HttpPatch("{id}/status")] //For techs to upddate
        public async Task<IActionResult> UpdateTicketStatus(int id, TicketUpdateStatusDTO statusDTO)
        {
            if (!IsStatusValid(statusDTO.Status))
            {
                return BadRequest("Invalid status.");
            }

            string? idClaim =
                 User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            bool isAdmin = User.IsInRole("Admin");


            var response = await _ticketService.UpdateTicketStatus(id, statusDTO ,currentUserId, isAdmin);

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
        public async Task<IActionResult> AdminUpdateTicket(int id, TicketAdminUpdateDTO dto) // allows admis to update/change certian fields in the ticket
        {

            if (!IsPriorityValid(dto.Priority))
            {
                return BadRequest("Invalid priority.");
            }
            if (!IsStatusValid(dto.Status))
            {
                return BadRequest("Invalid status.");
            }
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


        bool IsPriorityValid(TicketSeverity? priority)
        {
            if (priority == null)
            {
                return true;
            }

            return Enum.IsDefined(typeof(TicketSeverity), priority.Value);
        }

        bool IsStatusValid(TicketStatus? status)
        {
            if (status == null)
            {
                return true;
            }

            return Enum.IsDefined(typeof(TicketStatus), status.Value);
        }



    }
}
