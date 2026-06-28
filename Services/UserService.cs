using Microsoft.EntityFrameworkCore;
using Ticket_API.Data;
using Ticket_API.DTO;
using Ticket_API.Models;


namespace Ticket_API.Services
{
    public class UserService : IUserService
    {
        private readonly TicketDbContext _dbContext;

        public UserService(TicketDbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task<List<UserResponseDTO>> GetUsers()
        {
            return await _dbContext.Users
                .Select(user => new UserResponseDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                })
                .ToListAsync();
        }





        public async Task<UserResponseDTO?> GetUserById(int id)
        {
            return await _dbContext.Users
                .Where(user => user.Id == id)
                .Select(user => new UserResponseDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                })
                .FirstOrDefaultAsync();
        }





        public async Task<UserResponseDTO?> UpdateUserRole(int id, UserUpdateRoleDTO request)
        {
            User? user = await _dbContext.Users
                .FirstOrDefaultAsync(user => user.Id == id);



            if (user == null)
            {
                return null;
            }

            // tech can not be reaassigned role if they have active tickets.
            if (user.Role == UserRole.Technician &&
                request.Role != UserRole.Technician)
            {
                bool hasAssignedTickets = await _dbContext.Tickets
                    .AnyAsync(ticket => ticket.AssignedToUserId == user.Id
                    && ticket.Status != TicketStatus.Closed);

                if (hasAssignedTickets)
                {
                    return null;
                }
            }

            user.Role = request.Role;

            await _dbContext.SaveChangesAsync();

            return new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }




        public async Task<bool> DeleteUser(int id)
        {
            User? user = await _dbContext.Users
                .FirstOrDefaultAsync(user => user.Id == id);

            if (user == null)
            {
                return false;
            }

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();

            return true;
        }
    }
}

