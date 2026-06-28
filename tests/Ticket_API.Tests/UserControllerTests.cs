using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ticket_API.Controllers;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;

namespace Ticket_API.Tests
{
    public class UserControllerTests
    {

    


        [Fact]
        public async Task GetUsers_ReturnsOk_WithUserResponseDTOList()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;


            var dbContext = new TicketDbContext(options);

            IUserService userService = new UserService(dbContext);
            UsersController controller = new UsersController(userService);

            dbContext.Users.Add(new User
            {
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "fake-hash",
                Role = UserRole.User
            });

            await dbContext.SaveChangesAsync();

        
            
            //Act
            IActionResult result = await controller.GetUsers();

            
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
           
            //Assert
            List<UserResponseDTO> users = Assert.IsType<List<UserResponseDTO>>(okResult.Value);
            
            
            Assert.Single(users);
            Assert.Equal("Test User", users[0].Name);
            Assert.Equal("test@example.com", users[0].Email);
            Assert.Equal(UserRole.User, users[0].Role);
        }







        [Fact]
        public async Task GetUserById_ReturnsNotFound_WhenUserDoesNotExist()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IUserService userService = new UserService(dbContext);
            UsersController controller = new UsersController(userService);

            //Act
            IActionResult result = await controller.GetUserById(999);

            //Assert
            Assert.IsType<NotFoundResult>(result);
        }






        [Fact]
        public async Task UpdateUserRole_ReturnsOk_AndUpdatesRole()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            User user = new User
            {
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "fake-hash",
                Role = UserRole.User
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            IUserService userService = new UserService(dbContext);
            UsersController controller = new UsersController(userService);

            UserUpdateRoleDTO request = new UserUpdateRoleDTO
            {
                Role = UserRole.Admin
            };

            //Act
            IActionResult result = await controller.UpdateUserRole(user.Id, request);

            //Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            
            
            UserResponseDTO response = Assert.IsType<UserResponseDTO>(okResult.Value);

            Assert.Equal(UserRole.Admin, response.Role);

            User? updatedUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.NotNull(updatedUser);
            Assert.Equal(UserRole.Admin, updatedUser.Role);
        }







        [Fact]
        public async Task DeleteUser_ReturnsOk_AndRemovesUser()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            User user = new User
            {
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "fake-hash",
                Role = UserRole.User
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            IUserService userService = new UserService(dbContext);
            UsersController controller = new UsersController(userService);

            //Act
            IActionResult result = await controller.DeleteUser(user.Id);
            
            //Assert
            Assert.IsType<OkResult>(result);

            User? deletedUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.Null(deletedUser);
     
        }









        [Fact]
        public async Task UpdateUserRole_UnassignsActiveTickets_WhenTechnicianIsDemoted()
        {
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var dbContext = new TicketDbContext(options);

            User technician = new User { Role = UserRole.Technician };
            
            dbContext.Users.Add(technician);
            await dbContext.SaveChangesAsync();

            Ticket ticket = new Ticket
            {
                Title = "Printer",
                Description = "Printer is broken",
                Status = TicketStatus.Open,
                AssignedToUserId = technician.Id
            };

            dbContext.Tickets.Add(ticket);
            await dbContext.SaveChangesAsync();

            UserService service = new UserService(dbContext);
            UserUpdateRoleDTO request = new UserUpdateRoleDTO
            {
                Role = UserRole.User
            };

            UserResponseDTO? result =
                await service.UpdateUserRole(technician.Id, request);

            
            Assert.Equal(UserRole.User, technician.Role);


            Assert.Null(result); // changing fron not null to null to check ci pipline fails.
            Assert.Equal(UserRole.User, result.Role);

            Ticket? updatedTicket = await dbContext.Tickets
                .FirstOrDefaultAsync(t => t.Id == ticket.Id);

            Assert.NotNull(updatedTicket);
            Assert.Null(updatedTicket.AssignedToUserId);


        }









    }
}

