using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Runtime.CompilerServices;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Ticket_API.DTO;
using Ticket_API.Models;

namespace Ticket_API.Tests
{
    public class AuthorizationIntegrationTests : IClassFixture<TicketApiFactory>
    {
        private readonly HttpClient _client;

        public AuthorizationIntegrationTests(TicketApiFactory factory)
        {
            _client = factory.CreateClient();
        }





        [Fact]
        public async Task GetTickets_ReturnsUnauthorized_WithoutToken()
        {
            HttpResponseMessage response = await _client.GetAsync("/api/tickets");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);


        }




        [Fact]
        public async Task Login_ReturnsToken_WhenCredentialsAreValid()
        {
            UserLoginResponseDTO result = await RegisterAndLoginUser();

            Assert.False(string.IsNullOrWhiteSpace(result.Token));
            Assert.Equal(UserRole.User, result.Role);
        }








        [Fact]
        public async Task GetUsers_ReturnsUnathorized_ForRegularUser()
        {
            UserLoginResponseDTO user = await RegisterAndLoginUser();

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/users");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);

            HttpResponseMessage response = await _client.SendAsync(request);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }








        [Fact]
        public async Task Register_ReturnsBadRequest_WhenRequestIsInvalid()
        {
            UserRegisterRequestDTO invalidRequest =
                new UserRegisterRequestDTO
                {
                    Name = "",
                    Email = "not-an-email",
                    Password = "short"
                };

            HttpResponseMessage response =
                await _client.PostAsJsonAsync(
                    "/api/auth/register",
                    invalidRequest);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }





       



        private async Task<UserLoginResponseDTO> RegisterAndLoginUser()
        {
            string email = $"user-{Guid.NewGuid()}@example.com";

            UserRegisterRequestDTO registration = new UserRegisterRequestDTO
            {
                Name = "Integration User",
                Email = email,
                Password = "Password123!"
            };



            HttpResponseMessage registerResponse =
                await _client.PostAsJsonAsync("/api/auth/register", registration);


            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);


            UserLoginRequestDTO login = new UserLoginRequestDTO
            {
                Email = email,
                Password = "Password123!"
            };


            HttpResponseMessage loginResponse =
                await _client.PostAsJsonAsync("/api/auth/login", login);


            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);


            UserLoginResponseDTO? result =
                await loginResponse.Content.ReadFromJsonAsync<UserLoginResponseDTO>();

            Assert.NotNull(result);
            return result;
        }


    }
}
