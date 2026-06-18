using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_API.Controllers;
using Ticket_API.Data;
namespace Ticket_API.Tests;

public class TicketControllerTests
{
    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: "GetTicketById_NotFound_Test")
            .Options;

        var dbContext = new TicketDbContext(options);

        var controller = new TicketsController(dbContext);

        IActionResult result = await controller.GetTicketById(999);

        Assert.IsType<NotFoundResult>(result);
    }
}