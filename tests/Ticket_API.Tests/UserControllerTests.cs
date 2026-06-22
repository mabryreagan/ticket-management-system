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

        IUserService _userService;

        public UserControllerTests(IUserService userService)
        {
            _userService = userService;
        
        }


        [Fact]
        public async Task GetUsers_ReturnsOk_WithUserResponseDTOList()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;


            var dbContext = new TicketDbContext(options);

            

            dbContext.Users.Add(new User
            {
                Name = "Test User",
                Email = "test@example.com",
                PasswordHash = "fake-hash",
                Role = UserRole.User
            });

            await dbContext.SaveChangesAsync();

            UsersController controller = new UsersController(_userService);
            
            
            //Act
            IActionResult result = await controller.GetUsers();

            
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
           
            //Assert
            List<UserLoginResponseDTO> users = Assert.IsType<List<UserLoginResponseDTO>>(okResult.Value);
            
            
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

            UsersController controller = new UsersController(_userService);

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

            UsersController controller = new UsersController(_userService);

            UserUpdateRoleDTO request = new UserUpdateRoleDTO
            {
                Role = UserRole.Admin
            };

            //Act
            IActionResult result = await controller.UpdateUserRole(user.Id, request);

            //Assert
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result);
            
            
            UserLoginResponseDTO response = Assert.IsType<UserLoginResponseDTO>(okResult.Value);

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

            UsersController controller = new UsersController(_userService);

            //Act
            IActionResult result = await controller.DeleteUser(user.Id);
            
            //Assert
            Assert.IsType<OkResult>(result);

            User? deletedUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            Assert.Null(deletedUser);
        }
    }
}

