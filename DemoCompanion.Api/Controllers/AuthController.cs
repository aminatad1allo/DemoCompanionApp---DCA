using DemoCompanion.Api.Services.Authentication;
using DemoCompanion.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemoCompanion.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await authService.AuthenticateAsync(loginDto);

            if (!result.Success)
                return Unauthorized(result.Message);

            return Ok(result);
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationDto registrationDto)
        {
            var result = await authService.RegisterAsync(registrationDto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

    }
}