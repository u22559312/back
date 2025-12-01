using Microsoft.AspNetCore.Mvc;
using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.Models.IRepositories;
using RunningSystemAPI.ViewModel;
using System;
using System.Threading.Tasks;

namespace RunningSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApparelSizeController : ControllerBase
    {
        private readonly IApparelSizeRepository _apparelSizeRepository;

        public ApparelSizeController(IApparelSizeRepository apparelSizeRepository)
        {
            _apparelSizeRepository = apparelSizeRepository ?? throw new ArgumentNullException(nameof(apparelSizeRepository));
        }

        [HttpGet("GetAllApparelSizes")]
        public async Task<IActionResult> GetAllApparelSizes()
        {
            try
            {
                var results = await _apparelSizeRepository.GetAllApparelSizesAsync();
                return Ok(results);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support");
            }
        }

        [HttpGet]
        [Route("GetApparelSize/{sizeId}")]
        public async Task<IActionResult> GetApparelSizeAsync(int sizeId)
        {
            try
            {
                var results = await _apparelSizeRepository.GetApparelSizeAsync(sizeId);

                if (results == null) return NotFound("Apparel Size does not exist");

                return Ok(results);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }
        }

        [HttpPost]
        [Route("AddApparelSize")]
        public async Task<IActionResult> AddApparelSize(ApparelSizeViewModel asvm)
        {
            var apparelSize = new ApparelSize
            {
                ApparelSizeName = asvm.ApparelSizeName,
                ApparelSizeDescription = asvm.ApparelSizeDescription,
            };

            try
            {
                _apparelSizeRepository.Add(apparelSize);
                await _apparelSizeRepository.SaveChangesAsync();
                return Ok(apparelSize);
            }
            catch (Exception ex)
            {
                return BadRequest("Invalid transaction: " + ex.Message);
            }
        }

        [HttpPut]
        [Route("EditApparelSize/{sizeId}")]
        public async Task<ActionResult<ApparelSize>> EditApparelSize(int sizeId, ApparelSizeViewModel asvm)
        {
            try
            {
                var existingApparelSize = await _apparelSizeRepository.GetApparelSizeAsync(sizeId);
                if (existingApparelSize == null) return NotFound($"The apparel size does not exist");

                existingApparelSize.ApparelSizeName = asvm.ApparelSizeName;
                existingApparelSize.ApparelSizeDescription = asvm.ApparelSizeDescription;

                if (await _apparelSizeRepository.SaveChangesAsync())
                {
                    return Ok(existingApparelSize);
                }
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }

            return BadRequest("Your request is invalid.");
        }

        [HttpDelete]
        [Route("DeleteApparelSize/{sizeId}")]
        public async Task<IActionResult> DeleteApparelSize(int sizeId)
        {
            try
            {
                var existingApparelSize = await _apparelSizeRepository.GetApparelSizeAsync(sizeId);
                if (existingApparelSize == null) return NotFound($"Apparel size doesn't exist");
                _apparelSizeRepository.Remove(existingApparelSize);

                if (await _apparelSizeRepository.SaveChangesAsync()) return Ok(existingApparelSize);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }

            return BadRequest("Your request is invalid");
        }
    }
}
