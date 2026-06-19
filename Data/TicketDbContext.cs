using Microsoft.EntityFrameworkCore;
using Ticket_API.Models;

namespace Ticket_API.Data
{
    public class TicketDbContext(DbContextOptions options) : DbContext(options)
    {
        // Tell EF about my Entities
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<User> Users { get; set; }

       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Prevent unwanted Cascade behavior. If User who created ticket is deleted, do not delete the ticket that was associated to that user
            modelBuilder.Entity<Ticket>()
                .HasOne(ticket => ticket.CreatedByUser)
                .WithMany(user => user.CreatedTickets)
                .HasForeignKey(ticket => ticket.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
            
            //Prevent unwanted Cascade behavior. If User who is assigned to the ticket is deleted, do not delete the ticket that was associated to that user
            modelBuilder.Entity<Ticket>()
                .HasOne(ticket => ticket.AssignedToUser)
                .WithMany(user => user.AssignedTickets)
                .HasForeignKey(ticket => ticket.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            //Ensure email uniquness
            modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();
        }

    }
}
