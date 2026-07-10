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
            public UserRegisterResponseDTO? RegisterResult { get; set; }
            public UserLoginResponseDTO? LoginResult { get; set; }

            public Task<UserRegisterResponseDTO?> RegisterUser(UserRegisterRequestDTO request)
            {
                return Task.FromResult(RegisterResult);
            }

            public Task<UserLoginResponseDTO?> LoginUser(UserLoginRequestDTO request)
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

            UserRegisterRequestDTO request = new UserRegisterRequestDTO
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

            fakeService.RegisterResult = new UserRegisterResponseDTO
            {
                Id = 1,
                Name = "Test User",
                Email = "test@example.com",
                Role = Models.UserRole.User
            };

            AuthController controller = new AuthController(fakeService);

            UserRegisterRequestDTO request = new UserRegisterRequestDTO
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

            fakeService.LoginResult = new UserLoginResponseDTO
            {
                Id = 1,
                Name = "Test User",
                Email = "test@example.com",
                Role = Models.UserRole.User
            };

            AuthController controller = new AuthController(fakeService);

            UserLoginRequestDTO request = new UserLoginRequestDTO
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

            UserLoginRequestDTO request = new UserLoginRequestDTO
            {
                Email = "test@example.com",
                Password = "WrongPassword123!"
            };

            IActionResult result = await controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }


    }
}
