using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_API.Services;

namespace Ticket_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketReportController : ControllerBase
    {

        private readonly ITicketReportService _reportService;

        public TicketReportController(ITicketReportService reportService)
        {
            this._reportService = reportService;
        }

        //Endpoints

        [HttpGet]
        public async  Task<IActionResult> GetTicketReport()
        {

            var results = await _reportService.GetTicketReportDTO();

            return Ok(results);

        }

        [HttpGet("technician-workload")]
        public async Task<IActionResult> GetTechnicianWorkloadReport()
        {
            var result = await _reportService.GetTechnicianWorkloadReport();
            return Ok(result);
        }



    }
}
