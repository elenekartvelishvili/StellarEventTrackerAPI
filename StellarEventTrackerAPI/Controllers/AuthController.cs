using Microsoft.AspNetCore.Mvc;
using StellarEventTrackerAPI.Services;
using StellarEventTrackerAPI.DTOs;
namespace StellarEventTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase

    {
        private readonly AuthService _service;
        public AuthController(AuthService service)
        {
            _service = service;
        }

        [HttpPost("register")]

        public IActionResult Register(RegisterDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _service.RegisterUser(dto);
            return Ok("user registered successfully");
        }
        [HttpPost("login")]
        public IActionResult Login(LoginDTO dto)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var token = _service.LoginUser(dto);
            if (token == null)
            {
                return Unauthorized("Invalid credentials");
            }
            return Ok(new { token });
            
               
           


        }
    }
}