using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_API.Controllers;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;
namespace Ticket_API.Tests;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


public class TicketControllerTests
{




    private TicketDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TicketDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TicketDbContext(options);
    }





    [Fact]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
    {
        var dbContext = CreateContext();
        var ticketService = new TicketService(dbContext);
        var controller = new TicketsController(ticketService);

        ClaimsIdentity identity = new ClaimsIdentity(
            new[]
            {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, UserRole.Admin.ToString())
            },
            "TestAuthentication");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        IActionResult result = await controller.GetTicketById(999);

        Assert.IsType<NotFoundResult>(result);
    }





    [Fact]
    public async Task GetTicketById_ReturnsOk_WithTicketResponseDTO_WhenTicketExists()
    {
        var dbContext = CreateContext();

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

        ClaimsIdentity identity = new ClaimsIdentity(
            new[]
            {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, UserRole.Admin.ToString())
            },
            "TestAuthentication");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        IActionResult result =
            await controller.GetTicketById(ticket.Id);

        OkObjectResult okResult =
            Assert.IsType<OkObjectResult>(result);

        TicketResponseDTO response =
            Assert.IsType<TicketResponseDTO>(okResult.Value);

        Assert.Equal(ticket.Id, response.Id);
        Assert.Equal("Test Ticket", response.Title);
        Assert.Equal("Test description", response.Description);
        Assert.Equal(TicketSeverity.High, response.Priority);
        Assert.Equal(TicketStatus.Open, response.Status);
    }









    [Fact]
    public async Task InsertTicket_ReturnsOk_WithTicketResponseDTO()
    {
        var dbContext = CreateContext();

        var ticketService = new TicketService(dbContext);


        User testUser = new User
        {
            Name = "Test User",
            Email = "test@example.com",
            PasswordHash = "fake-hash",
            Role = UserRole.User
        };

        dbContext.Users.Add(testUser);
        await dbContext.SaveChangesAsync();


        var controller = new TicketsController(ticketService);

        ClaimsIdentity identity = new ClaimsIdentity(
        new[]
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            testUser.Id.ToString()),

        new Claim(
            ClaimTypes.Role,
            UserRole.User.ToString())
    },
         "TestAuthentication");

        ClaimsPrincipal testPrincipal = new ClaimsPrincipal(identity);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = testPrincipal
            }
        };


        TicketCreateDTO request = new TicketCreateDTO
        {
            Title = "New Ticket",
            Description = "Created from test",
            Priority = TicketSeverity.Medium
        };

        IActionResult result = await controller.CreateTicket(request);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        TicketResponseDTO response = Assert.IsType<TicketResponseDTO>(okResult.Value);

        Assert.Equal(testUser.Id, response.CreatedByUserId);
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
        var dbContext = CreateContext();    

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
        var dbContext = CreateContext();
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
        var dbContext = CreateContext();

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

        ClaimsIdentity identity = new ClaimsIdentity(
            new[]
            {
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimTypes.Role, UserRole.Admin.ToString())
            },
            "TestAuthentication");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        IActionResult result =
            await controller.SearchTickets("printer", null, null, true);

        OkObjectResult okResult =
            Assert.IsType<OkObjectResult>(result);

        List<TicketResponseDTO> response =
            Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        Assert.Single(response);
        Assert.Equal(printerTicket.Id, response[0].Id);
        Assert.Equal("Printer not working", response[0].Title);
    }









    [Fact]
    public async Task UpdateStatus_Succeeds_WhenTechnicianIsAssigned()
    {
        using var dbContext = CreateContext();

        User technician = new User { Role = UserRole.Technician };
        dbContext.Users.Add(technician);
        await dbContext.SaveChangesAsync();

        Ticket ticket = new Ticket
        {
            Title = "Printer",
            Description = "Printer is broken",
            AssignedToUserId = technician.Id
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketUpdateStatusDTO request =
            new TicketUpdateStatusDTO { Status = TicketStatus.InProgress };

        TicketResponseDTO? result = await service.UpdateTicketStatus(
            ticket.Id, request, technician.Id, false);

        Assert.NotNull(result);
        Assert.Equal(TicketStatus.InProgress, result.Status);
    }










    [Fact]
    public async Task UpdateStatus_ReturnsNull_WhenTechnicianIsNotAssigned()
    {
        using var dbContext = CreateContext();

        User assignedTechnician = new User { Role = UserRole.Technician };
        User otherTechnician = new User { Role = UserRole.Technician };

        dbContext.Users.AddRange(assignedTechnician, otherTechnician);
        await dbContext.SaveChangesAsync();

        Ticket ticket = new Ticket
        {
            Title = "Printer",
            Description = "Printer is broken",
            AssignedToUserId = assignedTechnician.Id
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketUpdateStatusDTO request =
            new TicketUpdateStatusDTO { Status = TicketStatus.Resolved };

        TicketResponseDTO? result = await service.UpdateTicketStatus(
            ticket.Id, request, otherTechnician.Id, false);

        Assert.Null(result);
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }








    [Fact]
    public async Task UpdateStatus_Succeeds_WhenUserIsAdmin()
    {
        using var dbContext = CreateContext();

        Ticket ticket = new Ticket
        {
            Title = "Printer",
            Description = "Printer is broken"
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketUpdateStatusDTO request =
            new TicketUpdateStatusDTO { Status = TicketStatus.Resolved };

        TicketResponseDTO? result = await service.UpdateTicketStatus(
            ticket.Id, request, 999, true);

        Assert.NotNull(result);
        Assert.Equal(TicketStatus.Resolved, result.Status);
    }









    [Fact]
    public async Task AssignTicket_ReturnsNull_WhenTicketIsClosed()
    {
        using var dbContext = CreateContext();

        User technician = new User { Role = UserRole.Technician };
        dbContext.Users.Add(technician);
        await dbContext.SaveChangesAsync();

        Ticket ticket = new Ticket
        {
            Title = "Closed Ticket",
            Description = "Already closed",
            Status = TicketStatus.Closed
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketAssignDTO request = new TicketAssignDTO
        {
            AssignedToUserId = technician.Id
        };

        TicketResponseDTO? result =
            await service.AssignTicket(ticket.Id, request);

        Assert.Null(result);
        Assert.Null(ticket.AssignedToUserId);
    }










    [Fact]
    public async Task AssignTicket_ReturnsNull_WhenUserIsNotTechnician()
    {
        using var dbContext = CreateContext();

        User regularUser = new User { Role = UserRole.User };
        dbContext.Users.Add(regularUser);

        Ticket ticket = new Ticket
        {
            Title = "Printer",
            Description = "Printer is broken"
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketAssignDTO request = new TicketAssignDTO
        {
            AssignedToUserId = regularUser.Id
        };

        TicketResponseDTO? result =
            await service.AssignTicket(ticket.Id, request);

        Assert.Null(result);
        Assert.Null(ticket.AssignedToUserId);
    }











    [Fact]
    public async Task AdminUpdate_ReturnsNull_WhenAssignedUserIsNotTechnician()
    {
        using var dbContext = CreateContext();

        User regularUser = new User { Role = UserRole.User };
        dbContext.Users.Add(regularUser);

        Ticket ticket = new Ticket
        {
            Title = "Laptop",
            Description = "Laptop is broken"
        };

        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync();

        TicketService service = new TicketService(dbContext);
        TicketAdminUpdateDTO request = new TicketAdminUpdateDTO
        {
            AssignedToUserId = regularUser.Id
        };

        TicketResponseDTO? result =
            await service.UpdateTicketAdmin(ticket.Id, request);

        Assert.Null(result);
        Assert.Null(ticket.AssignedToUserId);
    }



    [Fact]
    public async Task GetTickets_UserSeesOnlyTicketsTheyCreated()
    {
        var dbContext = CreateContext();

        Ticket ownTicket = new Ticket
        {
            Title = "My ticket",
            Description = "Created by current user",
            CreatedByUserId = 1
        };

        Ticket otherTicket = new Ticket
        {
            Title = "Other ticket",
            Description = "Created by another user",
            CreatedByUserId = 2
        };

        dbContext.Tickets.AddRange(ownTicket, otherTicket);
        await dbContext.SaveChangesAsync();

        TicketsController controller =
            CreateController(dbContext, 1, UserRole.User);

        IActionResult result = await controller.GetTickets();

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        List<TicketResponseDTO> response =
            Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        Assert.Single(response);
        Assert.Equal(ownTicket.Id, response[0].Id);
    }



    [Fact]
    public async Task GetTickets_TechnicianSeesOnlyAssignedTickets()
    {
        var dbContext = CreateContext();

        Ticket assignedTicket = new Ticket
        {
            Title = "Assigned ticket",
            Description = "Assigned to current technician",
            AssignedToUserId = 1
        };

        Ticket otherTicket = new Ticket
        {
            Title = "Other ticket",
            Description = "Assigned to another technician",
            AssignedToUserId = 2
        };

        dbContext.Tickets.AddRange(assignedTicket, otherTicket);
        await dbContext.SaveChangesAsync();

        TicketsController controller =
            CreateController(dbContext, 1, UserRole.Technician);

        IActionResult result = await controller.GetTickets();

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        List<TicketResponseDTO> response =
            Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        Assert.Single(response);
        Assert.Equal(assignedTicket.Id, response[0].Id);
    }


    [Fact]
    public async Task GetTickets_AdminSeesAllTickets()
    {
        var dbContext = CreateContext();

        dbContext.Tickets.AddRange(
            new Ticket { Title = "First", Description = "First ticket" },
            new Ticket { Title = "Second", Description = "Second ticket" });

        await dbContext.SaveChangesAsync();

        TicketsController controller =
            CreateController(dbContext, 1, UserRole.Admin);

        IActionResult result = await controller.GetTickets();

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        List<TicketResponseDTO> response =
            Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        Assert.Equal(2, response.Count);
    }


    [Theory]
    [InlineData(UserRole.User)]
    [InlineData(UserRole.Technician)]
    public async Task GetTicketById_ReturnsNotFound_WhenTicketIsNotAccessible(
    UserRole role)
    {
        var dbContext = CreateContext();

        Ticket inaccessibleTicket = new Ticket
        {
            Title = "Restricted",
            Description = "Belongs to another user",
            CreatedByUserId = 2,
            AssignedToUserId = 2
        };

        dbContext.Tickets.Add(inaccessibleTicket);
        await dbContext.SaveChangesAsync();

        TicketsController controller =
            CreateController(dbContext, 1, role);

        IActionResult result =
            await controller.GetTicketById(inaccessibleTicket.Id);

        Assert.IsType<NotFoundResult>(result);
    }

    [Theory]
    [InlineData(UserRole.User)]
    [InlineData(UserRole.Technician)]
    [InlineData(UserRole.Admin)]
    public async Task SearchTickets_ReturnsOnlyTicketsVisibleToRole(UserRole role)
    {
        var dbContext = CreateContext();

        Ticket createdTicket = new Ticket
        {
            Title = "Printer created",
            Description = "Printer problem",
            CreatedByUserId = 1,
            AssignedToUserId = 2
        };

        Ticket assignedTicket = new Ticket
        {
            Title = "Printer assigned",
            Description = "Printer problem",
            CreatedByUserId = 2,
            AssignedToUserId = 1
        };

        dbContext.Tickets.AddRange(createdTicket, assignedTicket);
        await dbContext.SaveChangesAsync();

        TicketsController controller = CreateController(dbContext, 1, role);

        IActionResult result =
            await controller.SearchTickets("printer", null, null, true);

        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
        List<TicketResponseDTO> response =
            Assert.IsType<List<TicketResponseDTO>>(okResult.Value);

        if (role == UserRole.User)
        {
            Assert.Single(response);
            Assert.Equal(createdTicket.Id, response[0].Id);
        }
        else if (role == UserRole.Technician)
        {
            Assert.Single(response);
            Assert.Equal(assignedTicket.Id, response[0].Id);
        }
        else
        {
            Assert.Equal(2, response.Count);
        }
    }



    private TicketsController CreateController(
    TicketDbContext dbContext,
    int userId,
    UserRole role)
    {
        var service = new TicketService(dbContext);
        var controller = new TicketsController(service);

        ClaimsIdentity identity = new ClaimsIdentity(
            new[]
            {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role.ToString())
            },
            "TestAuthentication");

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };

        return controller;
    }




}