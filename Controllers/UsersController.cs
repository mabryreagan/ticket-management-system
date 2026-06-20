using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_API.Data;
using Ticket_API.Models;
using Ticket_API.DTO;
using Microsoft.EntityFrameworkCore;
using Ticket_API.Services;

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
                        
                   return result == null? NotFound() : Ok(result); 
        }






        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, UpdateUserRoleDTO request)
        {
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
            var response = await _userService.DeleteUser(id);

            if (response)
            {
                return Ok();
            }


            return NotFound();
        }



    }
}
