using DemoCompanion.Api.Services.User;
using DemoCompanion.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DemoCompanion.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController(IUserService userService) : ControllerBase
    {

        [Authorize]
        [HttpPatch("ChangePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] ChangePasswordDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { Message = "Gebruikers-ID ongeldig of ontbreekt in token." });

            var result = await userService.UpdatePasswordAsync(userId, dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}