using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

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




    }
}
