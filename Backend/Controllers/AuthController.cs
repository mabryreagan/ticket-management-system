using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ticket_API.DTO;
using Ticket_API.Services;
using Microsoft.AspNetCore.Authorization;


namespace Ticket_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }





        //ENDPOINTS


        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequestDTO request)
        {
            UserRegisterResponseDTO? response = await _authService.RegisterUser(request);

            if (response == null)
            {
                return BadRequest("Email is already in use.");
            }

            return Ok(response);
        }





        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequestDTO request)
        {
            UserLoginResponseDTO? response = await _authService.LoginUser(request);

            if (response == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            return Ok(response);
        }


    }
}
