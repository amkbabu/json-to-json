using AutoMapper;
using ConfigurationApi.Models.Request1;
using ConfigurationApi.Models.Request2;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConfigurationController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ILogger<ConfigurationController> _logger;

    public ConfigurationController(IMapper mapper, ILogger<ConfigurationController> logger)
    {
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Converts Request-2 format to Request-1 format
    /// </summary>
    /// <param name="request2">The Request-2 JSON payload</param>
    /// <returns>Transformed Request-1 JSON</returns>
    [HttpPost("transform")]
    [ProducesResponseType(typeof(Request1Root), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult TransformConfiguration([FromBody] Request2Root request2)
    {
        try
        {
            if (request2 == null)
            {
                return BadRequest("Request body cannot be null");
            }

            _logger.LogInformation("Starting transformation from Request-2 to Request-1");

            // Map Request2 to Request1
            var request1 = _mapper.Map<Request1Root>(request2);

            _logger.LogInformation("Transformation completed successfully");

            return Ok(request1);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during transformation");
            return StatusCode(500, $"An error occurred during transformation: {ex.Message}");
        }
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });
    }
}
