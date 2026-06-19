using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ticket_API.Controllers;
using Ticket_API.DTO;
using Ticket_API.Services;

namespace Ticket_API.Tests
{
    public class AuthControllerTest
    {

        public class FakeAuthService : IAuthService
        {
            public UserResponseDTO? RegisterResult { get; set; }
            public UserResponseDTO? LoginResult { get; set; }

            public Task<UserResponseDTO?> RegisterUser(RegisterUserRequestDTO request)
            {
                return Task.FromResult(RegisterResult);
            }

            public Task<UserResponseDTO?> LoginUser(LoginUserRequestDTO request)
            {
                return Task.FromResult(LoginResult);
            }
        }


        [Fact]
        public async Task Register_ReturnsBadRequest_WhenEmailAlreadyExists()
        {
            FakeAuthService fakeService = new FakeAuthService();
            fakeService.RegisterResult = null;

            AuthController controller = new AuthController(fakeService);

            RegisterUserRequestDTO request = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            IActionResult result = await controller.Register(request);

            Assert.IsType<BadRequestObjectResult>(result);
        }


       

        [Fact]
        public async Task Register_ReturnsOk_WhenUserIsCreated()
        {
            FakeAuthService fakeService = new FakeAuthService();

            fakeService.RegisterResult = new UserResponseDTO
            {
                Id = 1,
                Name = "Test User",
                Email = "test@example.com",
                Role = Models.UserRole.User
            };

            AuthController controller = new AuthController(fakeService);

            RegisterUserRequestDTO request = new RegisterUserRequestDTO
            {
                Name = "Test User",
                Email = "test@example.com",
                Password = "Password123!"
            };

            IActionResult result = await controller.Register(request);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_ReturnsOk_WhenCredentialsAreValid()
        {
            FakeAuthService fakeService = new FakeAuthService();

            fakeService.LoginResult = new UserResponseDTO
            {
                Id = 1,
                Name = "Test User",
                Email = "test@example.com",
                Role = Models.UserRole.User
            };

            AuthController controller = new AuthController(fakeService);

            LoginUserRequestDTO request = new LoginUserRequestDTO
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            IActionResult result = await controller.Login(request);

            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenCredentialsAreInvalid()
        {
            FakeAuthService fakeService = new FakeAuthService();

            fakeService.LoginResult = null;

            AuthController controller = new AuthController(fakeService);

            LoginUserRequestDTO request = new LoginUserRequestDTO
            {
                Email = "test@example.com",
                Password = "WrongPassword123!"
            };

            IActionResult result = await controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }


    }
}
