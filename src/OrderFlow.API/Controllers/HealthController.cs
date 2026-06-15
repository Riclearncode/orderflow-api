using Microsoft.AspNetCore.Mvc;
using OrderFlow.Application.Common.Models;

namespace OrderFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> Get()
    {
        var data = new
        {
            service = "OrderFlow API",
            status = "Healthy",
            timestampUtc = DateTimeOffset.UtcNow
        };

        return Ok(ApiResponse<object>.Success(data));
    }
}
