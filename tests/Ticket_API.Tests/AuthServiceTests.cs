using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;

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

            IConfiguration configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
        { "Jwt:Key", "ThisIsMyLongDevelopmentJwtSecretKeyForTicketAPI12345" },
        { "Jwt:Issuer", "TicketAPI" },
        { "Jwt:Audience", "TicketAPIUsers" }
        })
        .Build();

            var dbContext = new TicketDbContext(options);
           


            IAuthService authService = new AuthService(dbContext , configuration);

         
            UserRegisterRequestDTO request = new UserRegisterRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };
            
            //ACT
            UserRegisterResponseDTO? result = await authService.RegisterUser(request);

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

            IConfiguration configuration = new ConfigurationBuilder()
     .AddInMemoryCollection(new Dictionary<string, string?>
     {
        { "Jwt:Key", "ThisIsMyLongDevelopmentJwtSecretKeyForTicketAPI12345" },
        { "Jwt:Issuer", "TicketAPI" },
        { "Jwt:Audience", "TicketAPIUsers" }
     })
     .Build();

            IAuthService authService = new AuthService(dbContext, configuration);


            UserRegisterRequestDTO request = new UserRegisterRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            //ACT
            UserRegisterResponseDTO? result = await authService.RegisterUser(request);

            //Assert
            Assert.NotNull(result);

            //Arrange
            UserRegisterRequestDTO request2 = new UserRegisterRequestDTO
            {
                Name = "Test User2",
                Email = "test@example.com",
                Password = "Password123!"
            };

            //Act
            UserRegisterResponseDTO? result2 = await authService.RegisterUser(request2);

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

            IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
   {
               { "Jwt:Key", "ThisIsMyLongDevelopmentJwtSecretKeyForTicketAPI12345" },
               { "Jwt:Issuer", "TicketAPI" },
               { "Jwt:Audience", "TicketAPIUsers" }
               })
                 .Build();

            IAuthService authService = new AuthService(dbContext, configuration);

            UserRegisterRequestDTO registerRequest = new UserRegisterRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            await authService.RegisterUser(registerRequest);


            Assert.NotNull(registerRequest);

            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            // Act
            UserLoginResponseDTO? result = await authService.LoginUser(loginRequest);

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

            IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
   {
               { "Jwt:Key", "ThisIsMyLongDevelopmentJwtSecretKeyForTicketAPI12345" },
               { "Jwt:Issuer", "TicketAPI" },
               { "Jwt:Audience", "TicketAPIUsers" }
               })
                 .Build();

            IAuthService authService = new AuthService(dbContext, configuration);


            UserRegisterRequestDTO registerRequest = new UserRegisterRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            await authService.RegisterUser(registerRequest);


            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "missing@example.com",
                Password = "Password123!"
            };

            // Act
            UserLoginResponseDTO? result = await authService.LoginUser(loginRequest);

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

            IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
   {
               { "Jwt:Key", "ThisIsMyLongDevelopmentJwtSecretKeyForTicketAPI12345" },
               { "Jwt:Issuer", "TicketAPI" },
               { "Jwt:Audience", "TicketAPIUsers" }
               })
                 .Build();

            IAuthService authService = new AuthService(dbContext, configuration);

            UserRegisterRequestDTO registerRequest = new UserRegisterRequestDTO
            {
                Name = "Test Name",
                Email = "test@example.com",
                Password = "Password123!"
            };

            UserRegisterResponseDTO? registeredUser = await authService.RegisterUser(registerRequest);

            Assert.NotNull(registeredUser);

            UserLoginRequestDTO loginRequest = new UserLoginRequestDTO
            {
                Email = "test@example.com",
                Password = "WrongPassword123!"
            };

            // Act
            UserLoginResponseDTO? result = await authService.LoginUser(loginRequest);
            
            // Assert
            Assert.Null(result);
        }





    }
}
