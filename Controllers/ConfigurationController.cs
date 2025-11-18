using AutoMapper;
using ConfigurationApi.Models.HeadlessApiRequest;
using ConfigurationApi.Models.TxComitResponse;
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
    /// Converts TxComitResponse format to HeadlessApiRequest format
    /// </summary>
    /// <param name="txComitResponse">The TxComitResponse JSON payload</param>
    /// <returns>Transformed HeadlessApiRequest JSON</returns>
    [HttpPost("transform")]
    [ProducesResponseType(typeof(HeadlessApiRequestRoot), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult TransformConfiguration([FromBody] TxComitResponseRoot txComitResponse)
    {
        try
        {
            if (txComitResponse == null)
            {
                return BadRequest("Request body cannot be null");
            }

            _logger.LogInformation("Starting transformation from TxComitResponse to HeadlessApiRequest");

            // Map TxComitResponse to HeadlessApiRequest
            var headlessApiRequest = _mapper.Map<HeadlessApiRequestRoot>(txComitResponse);

            _logger.LogInformation("Transformation completed successfully");

            return Ok(headlessApiRequest);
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
