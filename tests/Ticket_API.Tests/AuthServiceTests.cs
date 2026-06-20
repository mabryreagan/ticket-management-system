using Microsoft.EntityFrameworkCore;
using Ticket_API.Data;
using Ticket_API.Models;
using Ticket_API.Services;
using Ticket_API.DTO;

namespace Ticket_API.Tests
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task RegisterUser_ReturnsUserResponse_WhenEmailIsNew()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IAuthService authService = new AuthService(dbContext);

         
            RegisterUserRequestDTO request = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };
            
            //ACT
            UserResponseDTO? result = await authService.RegisterUser(request);

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Test User", result.Name);
            Assert.Equal("test@example.com", result.Email);
            Assert.Equal(UserRole.User, result.Role);
            
            
            User? savedUser = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == "test@example.com");

            Assert.NotNull(savedUser);
            Assert.False(string.IsNullOrWhiteSpace(savedUser.PasswordHash));
            Assert.NotEqual("Password123!", savedUser.PasswordHash);
    

        }

        [Fact]
        public async Task RegisterUser_ReturnsUserResponse_WhenEmailAlreadyExists()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IAuthService authService = new AuthService(dbContext);


            RegisterUserRequestDTO request = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            //ACT
            UserResponseDTO? result = await authService.RegisterUser(request);

            //Assert
            Assert.NotNull(result);

            //Arrange
            RegisterUserRequestDTO request2 = new RegisterUserRequestDTO
            {
                Name = "Test User2",
                Email = "test@example.com",
                Password = "Password123!"
            };

            //Act
            UserResponseDTO? result2 = await authService.RegisterUser(request2);

            Assert.Null(result2);

        }

        [Fact]
        public async Task LoginUser_ReturnsUserResponse_WhenCredentialsAreValid()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IAuthService authService = new AuthService(dbContext);

            RegisterUserRequestDTO registerRequest = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            UserResponseDTO? registeredUser = await authService.RegisterUser(registerRequest);

            Assert.NotNull(registeredUser);

            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            // Act
            UserResponseDTO? result = await authService.LoginUser(loginRequest);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test User", result.Name);
            Assert.Equal("test@example.com", result.Email);
            Assert.Equal(UserRole.User, result.Role);
        }






        [Fact]
        public async Task LoginUser_ReturnsNull_WhenEmailDoesNotExist()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IAuthService authService = new AuthService(dbContext);

            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "missing@example.com",
                Password = "Password123!"
            };

            // Act
            UserResponseDTO? result = await authService.LoginUser(loginRequest);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task LoginUser_ReturnsNull_WhenPasswordIsIncorrect()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<TicketDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TicketDbContext(options);

            IAuthService authService = new AuthService(dbContext);

            RegisterUserRequestDTO registerRequest = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            UserResponseDTO? registeredUser = await authService.RegisterUser(registerRequest);

            Assert.NotNull(registeredUser);

            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "test@example.com",
                Password = "WrongPassword123!"
            };

            // Act
            UserResponseDTO? result = await authService.LoginUser(loginRequest);

            // Assert
            Assert.Null(result);
        }





    }
}
