using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ticket_API.Data;

namespace Ticket_API.Tests;

public class TestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "IntegrationTestSecretKey123456789012345",
                    ["Jwt:Issuer"] = "TicketAPI",
                    ["Jwt:Audience"] = "TicketAPIUsers"
                });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<
                DbContextOptions<TicketDbContext>>();

            services.AddDbContext<TicketDbContext>(options =>
                options.UseInMemoryDatabase(
                    "TicketApiIntegrationTests"));
        });




    }
}