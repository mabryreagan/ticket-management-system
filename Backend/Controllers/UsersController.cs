using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_API.Data;
using Ticket_API.Models;
using Ticket_API.DTO;
using Microsoft.EntityFrameworkCore;
using Ticket_API.Services;
using Microsoft.AspNetCore.Authorization;

namespace Ticket_API.Controllers
{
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

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var returnList = await _userService.GetUsers();
            return Ok(returnList);
        }




        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserById(id);

            return result == null ? NotFound() : Ok(result);
        }





        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, UserUpdateRoleDTO request)
        {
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




        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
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
