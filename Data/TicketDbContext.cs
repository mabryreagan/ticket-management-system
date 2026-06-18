using Microsoft.EntityFrameworkCore;
using Ticket_API.Models;

namespace Ticket_API.Data
{
    public class TicketDbContext(DbContextOptions options) : DbContext(options)
    {
        // Tell EF about my Entities
        public DbSet<Ticket> Tickets { get; set; }

    }
}
