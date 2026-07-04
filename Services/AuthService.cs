using Ticket_API.DTO;
using Ticket_API.Data;
using Microsoft.AspNetCore.Identity;
using Ticket_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;



namespace Ticket_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly TicketDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public AuthService(TicketDbContext ticketDbContext, IConfiguration configuration)
        {
            _dbContext = ticketDbContext;
            _configuration = configuration;
        }




        public async Task<UserRegisterResponseDTO?> RegisterUser(UserRegisterRequestDTO request) // Takes a RegisterUser DTO
        {

            bool emailExist = await _dbContext.Users.AnyAsync(u => u.Email == request.Email);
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

            UserRegisterResponseDTO response = new UserRegisterResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = request.Email,
                Role = user.Role

            };
              
            return response;

        }

        public async Task<UserLoginResponseDTO?> LoginUser(UserLoginRequestDTO request)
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

            string token = CreateToken(user);


            UserLoginResponseDTO response = new UserLoginResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = token
            };

            return response;
        }


        private string CreateToken(User user)
        {
            List<Claim> claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

            string? jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured");

            SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            SigningCredentials credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return tokenString;
        }



    }
}
