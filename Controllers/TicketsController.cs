using Microsoft.AspNetCore.Mvc;

namespace Ticket_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetTickects()
        {
            var tickets = new[]
       {
            new { Id = 1, Title = "Test Ticket", Status = "Open" },
            new { Id = 2, Title = "Second Ticket", Status = "In Progress" }
        };

            return Ok(tickets);
        }
    }
}
