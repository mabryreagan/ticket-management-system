using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_API.Controllers;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;
namespace Ticket_API.Tests;

public class TicketControllerTests
{
    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);

        IActionResult result = await controller.GetTicketById(999);

        Assert.IsType<NotFoundResult>(result);
    }






    [Fact]
    public async Task GetTicketById_ReturnsOk_WithTicketResponseDTO_WhenTicketExists()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        Ticket ticket = new Ticket
        {
            Title = "Test Ticket",
            Description = "Test description",
            Priority = TicketSeverity.High,
            Status = TicketStatus.Open
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);


        IActionResult result = await controller.GetTicketById(ticket.Id);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        TicketResponseDTO response = Assert.IsType<TicketResponseDTO>(okResult.Value);

        Assert.Equal(ticket.Id, response.Id);
        Assert.Equal("Test Ticket", response.Title);
        Assert.Equal("Test description", response.Description);
        Assert.Equal(TicketSeverity.High, response.Priority);
        Assert.Equal(TicketStatus.Open, response.Status);
    }








    [Fact]
    public async Task InsertTicket_ReturnsOk_WithTicketResponseDTO()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);


        TicketCreateDTO request = new TicketCreateDTO
        {
            Title = "New Ticket",
            Description = "Created from test",
            Priority = TicketSeverity.Medium
        };

        IActionResult result = await controller.CreateTicket(request);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        TicketResponseDTO response = Assert.IsType<TicketResponseDTO>(okResult.Value);

        Assert.True(response.Id > 0);
        Assert.Equal("New Ticket", response.Title);
        Assert.Equal("Created from test", response.Description);
        Assert.Equal(TicketSeverity.Medium, response.Priority);
        Assert.Equal(TicketStatus.Open, response.Status);

        Ticket? savedTicket = await dbContext.Tickets.FirstOrDefaultAsync(t => t.Id == response.Id);
        Assert.NotNull(savedTicket);
    }








    [Fact]
    public async Task UpdateTicket_ReturnsOk_WithUpdatedTicketResponseDTO()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        Ticket ticket = new Ticket
        {
            Title = "Original Title",
            Description = "Original description",
            Priority = TicketSeverity.Low,
            Status = TicketStatus.Open
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);


        TicketAdminUpdateDTO request = new TicketAdminUpdateDTO
        {
            Title = "Updated Title",
            Description = "Updated description",
            Priority = TicketSeverity.Critical,
            Status = TicketStatus.InProgress
        };

        IActionResult result = await controller.AdminUpdateTicket(ticket.Id, request);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        TicketResponseDTO response = Assert.IsType<TicketResponseDTO>(okResult.Value);

        Assert.Equal(ticket.Id, response.Id);
        Assert.Equal("Updated Title", response.Title);
        Assert.Equal("Updated description", response.Description);
        Assert.Equal(TicketSeverity.Critical, response.Priority);
        Assert.Equal(TicketStatus.InProgress, response.Status);
    }






    [Fact]
    public async Task DeleteTicket_ReturnsOk_AndRemovesTicket()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        Ticket ticket = new Ticket
        {
            Title = "Delete Me",
            Description = "Ticket to delete",
            Priority = TicketSeverity.Low,
            Status = TicketStatus.Open
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);


        IActionResult result = await controller.DeleteTicket(ticket.Id);

        Assert.IsType<OkResult>(result);

        Ticket? deletedTicket = await dbContext.Tickets.FirstOrDefaultAsync(t => t.Id == ticket.Id);
    
        Assert.Null(deletedTicket);
    }


    [Fact]
    public async Task SearchTickets_ReturnsOk_WithMatchingTickets()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var dbContext = new TicketDbContext(options);

        Ticket printerTicket = new Ticket
        {
            Title = "Printer not working",
            Description = "The HR printer is jammed",
            Priority = TicketSeverity.High,
            Status = TicketStatus.Open
        };

        Ticket laptopTicket = new Ticket
        {
            Title = "Laptop issue",
            Description = "User cannot log in",
            Priority = TicketSeverity.Low,
            Status = TicketStatus.Open
        };

        dbContext.Tickets.Add(printerTicket);
        dbContext.Tickets.Add(laptopTicket);
        await dbContext.SaveChangesAsync();

        var ticketService = new TicketService(dbContext);

        var controller = new TicketsController(ticketService);

        IActionResult result = await controller.SearchTickets("printer",null , null);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        List<TicketResponseDTO> response = Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        Assert.Single(response);
        Assert.Equal(printerTicket.Id, response[0].Id);
        Assert.Equal("Printer not working", response[0].Title);
    }


}