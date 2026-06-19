using Ticket_API.DTO;
using Ticket_API.Data;
using Microsoft.AspNetCore.Identity;
using Ticket_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Cryptography;


namespace Ticket_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly TicketDbContext _dbContext;

        public AuthService(TicketDbContext ticketDbContext)
        {
            _dbContext = ticketDbContext;
        }




        public async Task<UserResponseDTO?> RegisterUser(RegisterUserRequestDTO request) // Takes a RegisterUser DTO
        {
            
            bool emailExist = await _dbContext.Users.Where(u => u.Email == request.Email).AnyAsync();
            if (emailExist) { return null ; }

            User user = new User
            {
                Email = request.Email,
                Name = request.Name,
                Role = UserRole.User
            };

            PasswordHasher<User> passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            UserResponseDTO response = new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = request.Email,
                Role = user.Role

            };
              
            return response;

        }

        public async Task<UserResponseDTO?> LoginUser(LoginUserRequestDTO request)
        {
            //Determine If User Exists
           User? user = await _dbContext.Users
            .FirstOrDefaultAsync(u =>  u.Email == request.Email);
            if(user == null) {return null;}

            PasswordHasher<User> passwordHasher = new PasswordHasher<User>();

            PasswordVerificationResult passwordResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);


            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            UserResponseDTO response = new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return response;
        }




    }
}
