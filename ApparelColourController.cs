using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.Models.IRepositories;
using RunningSystemAPI.ViewModel;
using System;
using System.Threading.Tasks;

namespace RunningSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApparelColourController : ControllerBase
    {
        private readonly IApparelColourRepository _apparelColourRepository;
        private readonly ILogger<ApparelColourController> _logger;  // Declare the logger

        public ApparelColourController(IApparelColourRepository apparelColourRepository, ILogger<ApparelColourController> logger)
        {
            _apparelColourRepository = apparelColourRepository ?? throw new ArgumentNullException(nameof(apparelColourRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));  // Initialize the logger
        }

        [HttpGet("GetAllApparelColours")]
        public async Task<IActionResult> GetAllApparelColours()
        {
            try
            {
                _logger.LogInformation("GetAllApparelColours called.");
                var results = await _apparelColourRepository.GetAllApparelColoursAsync();
                _logger.LogInformation("GetAllApparelColours succeeded.");
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all apparel colours.");
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }
        }

        [HttpGet("GetApparelColour/{apparelColourId}")]
        public async Task<IActionResult> GetApparelColourAsync(int apparelColourId)
        {
            try
            {
                var results = await _apparelColourRepository.GetApparelColourAsync(apparelColourId);

                if (results == null) return NotFound("Apparel Colour does not exist");

                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting the apparel colour.");
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }
        }

        [HttpPost("AddApparelColour")]
        public async Task<IActionResult> AddApparelColour(ApparelColourViewModel atvm)
        {
            var apparelColour = new ApparelColour
            {
                ApparelColourName = atvm.ApparelColourName,
            };

            try
            {
                _apparelColourRepository.Add(apparelColour);
                await _apparelColourRepository.SaveChangesAsync();
                return Ok(apparelColour);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the apparel colour.");
                return BadRequest("Invalid transaction: " + ex.Message);
            }
        }

        [HttpPut("EditApparelColour/{apparelColourId}")]
        public async Task<ActionResult<ApparelColour>> EditApparelColour(int apparelColourId, ApparelColourViewModel atvm)
        {
            try
            {
                var existingApparelColour = await _apparelColourRepository.GetApparelColourAsync(apparelColourId);
                if (existingApparelColour == null) return NotFound("The apparel colour does not exist");

                existingApparelColour.ApparelColourName = atvm.ApparelColourName;

                if (await _apparelColourRepository.SaveChangesAsync())
                {
                    return Ok(existingApparelColour);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while editing the apparel colour.");
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }

            return BadRequest("Your request is invalid.");
        }

        [HttpDelete("DeleteApparelColour/{apparelColourId}")]
        public async Task<IActionResult> DeleteApparelColour(int apparelColourId)
        {
            try
            {
                var existingApparelColour = await _apparelColourRepository.GetApparelColourAsync(apparelColourId);
                if (existingApparelColour == null) return NotFound("Apparel colour doesn't exist");

                _apparelColourRepository.Remove(existingApparelColour);

                if (await _apparelColourRepository.SaveChangesAsync())
                    return Ok(existingApparelColour);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the apparel colour.");
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }

            return BadRequest("Your request is invalid.");
        }
    }
}
