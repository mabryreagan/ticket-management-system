using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticket_API.DTO;
using Ticket_API.Models;
using Ticket_API.Services;

namespace Ticket_API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }




        //ENDPOINTS

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var returnList = await _userService.GetUsers();
            return Ok(returnList);
        }




      
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserById(id);

            return result == null ? NotFound() : Ok(result);
        }





    
        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, UserUpdateRoleDTO request)
        {
            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            if (id == currentUserId)
            {
                return BadRequest("Admins cannot change their own role.");
            }

            if (!IsRoleValid(request.Role))
            {
                return BadRequest("Invalid Role");
            }

                var response = await _userService.UpdateUserRole(id, request);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }




      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            string? idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(idClaim, out int currentUserId))
            {
                return Unauthorized();
            }

            if (id == currentUserId)
            {
                return BadRequest("Admins cannot delete their own account.");
            }

            var response = await _userService.DeleteUser(id);

            if (response)
            {
                return Ok();
            }


            return NotFound();
        }



        bool IsRoleValid(UserRole role)
        {
            return Enum.IsDefined(typeof(UserRole), role);
        }

    }
}
