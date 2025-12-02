using DemoCompanion.Api.Services.WebHostToken;
using Microsoft.AspNetCore.Mvc;

namespace DemoCompanion.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebhostTokenController(IWebHostTokenService webHostTokenService) : ControllerBase
    {
        [HttpPost("GetAccesToken/{organisationId:int}")]
        public async Task<IActionResult> GetAccesToken(int organisationId)
        {
            var result = await webHostTokenService.GetWebhostAccesToken(organisationId);
            if (!result.Success)
                return StatusCode(502, result.Message);

            return Ok(result.Message);
        }
    }
}
