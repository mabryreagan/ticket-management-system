using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_API.Data;
using Ticket_API.Models;
using Ticket_API.DTO;
using Microsoft.EntityFrameworkCore;

namespace Ticket_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly TicketDbContext _dBContext;

        public UsersController(TicketDbContext ticketDbContext)
        {
            _dBContext = ticketDbContext;
        }





        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
          var returnList = await _dBContext.Users
                .Select(user => new UserResponseDTO
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,

                })
                .ToListAsync();
            return Ok(returnList);
        }





        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _dBContext.Users
                        .Where(user => user.Id == id)
                        .Select(user => new UserResponseDTO
                        {
                            Id = user.Id,
                            Name = user.Name,
                            Email = user.Email,
                            Role = user.Role,

                        }).FirstOrDefaultAsync();
                   return result == null? NotFound() : Ok(result); 
        }







        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, UpdateUserRoleDTO request)
        {
            User? user = await _dBContext.Users
                .FirstOrDefaultAsync(user => user.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            user.Role = request.Role;

            await _dBContext.SaveChangesAsync();

            //Update role
            UserResponseDTO response = new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return Ok(response);
        }





        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            User? user = await _dBContext.Users
                .FirstOrDefaultAsync(user => user.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            _dBContext.Users.Remove(user);
            await _dBContext.SaveChangesAsync();

            return Ok();
        }



    }
}
