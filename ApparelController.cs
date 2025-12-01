using Microsoft.AspNetCore.Mvc;
using RunningSystemAPI.Models.Apparels;
using RunningSystemAPI.Models.IRepositories;
using RunningSystemAPI.Models.Repositories;
using RunningSystemAPI.ViewModel;

namespace RunningSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApparelController : ControllerBase
    {
        private readonly IApparelRepository _apparelRepository;
        private readonly IApparelColourRepository _colourRepository;
        private readonly IApparelSizeRepository _sizeRepository;

        public ApparelController(IApparelRepository apparelRepository, IApparelColourRepository apparelColourRepository, IApparelSizeRepository sizeRepository)
        {
            _apparelRepository = apparelRepository;
            _colourRepository = apparelColourRepository;
            _sizeRepository = sizeRepository;
        }


        [HttpGet]
        [Route("GetAllApparels")] 
        public async Task<IActionResult> GetAllMembership()
        {
            try
            {
                var results = await _apparelRepository.GetAllApparelAsync();
                return Ok(results);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }
        }

        [HttpGet]
        [Route("GetApparel/{apparelId}")] 
        public async Task<IActionResult> GetApparelAsync(int apparelId)
        {
            try
            {
                var results = await _apparelRepository.GetApparelAsync(apparelId);

                if (results == null) return NotFound("Course does not exist");

                return Ok(results);
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }
        }


        //ADD APPAREL
        [HttpPost]
        [Route("AddApparel")]
        public async Task<IActionResult> AddApparel([FromBody] ApparelViewModel avm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Console.WriteLine("Received Apparel Data:");
            Console.WriteLine($"Name: {avm.ApparelName}");
            Console.WriteLine($"Description: {avm.ApparelDescription}");
            Console.WriteLine($"Price: {avm.ApparelPrice}");
            Console.WriteLine($"TypeId: {avm.ApparelTypeId}");
            Console.WriteLine($"SizeIds: {string.Join(", ", avm.ApparelSizeIds)}");
            Console.WriteLine($"ColourIds: {string.Join(", ", avm.ApparelColourIds)}");
            

            var apparel = new Apparel
            {
                ApparelName = avm.ApparelName,
                ApparelDescription = avm.ApparelDescription,
                ApparelPrice = avm.ApparelPrice,
                ApparelPicture = avm.ApparelPicture,
                ApparelTypeId = avm.ApparelTypeId
            };

            try
            {
                // Add the new apparel item
                _apparelRepository.Add(apparel);
                await _apparelRepository.SaveChangesAsync();

                //COLOUR BRIDGING ENTITY
                foreach (var colorId in avm.ApparelColourIds)
                {
                    var apparelColor = new ApparelColour_Apparel
                    {
                        ApparelId = apparel.ApparelId, // The newly created apparel ID
                        ApparelColourId = colorId
                    };
                    _colourRepository.Add(apparelColor);
                }
                await _colourRepository.SaveChangesAsync();
                //COLOUR BRIDGING ENTITY


                //COLOUR BRIDGING ENTITY
                foreach (var sizeId in avm.ApparelSizeIds)
                {
                    var apparelSize = new ApparelSize_Apparel
                    {
                        ApparelId = apparel.ApparelId, // The newly created apparel ID
                        ApparelSizeId = sizeId
                    };
                    _sizeRepository.Add(apparelSize);
                }
                await _sizeRepository.SaveChangesAsync();
                //COLOUR BRIDGING ENTITY


                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception occurred: " + ex.Message);
                Console.WriteLine("Stack trace: " + ex.StackTrace);
                return BadRequest("Invalid transaction: " + ex.InnerException.Message);
            }
        }





        [HttpPut]
        [Route("EditApparel/{apparelId}")]
        public async Task<ActionResult<Apparel>> EditApparel(int apparelId, ApparelViewModel avm)
        {
            try
            {
                var existingApparel = await _apparelRepository.GetApparelAsync(apparelId);
                if (existingApparel == null) return NotFound($"The apparel does not exist");

                existingApparel.ApparelName = avm.ApparelName;
                existingApparel.ApparelDescription = avm.ApparelDescription;
                existingApparel.ApparelPrice = avm.ApparelPrice;
                existingApparel.ApparelPicture = avm.ApparelPicture;
                existingApparel.ApparelTypeId = avm.ApparelTypeId;

                // Save changes for updating apparel
                var apparelSaveResult = await _apparelRepository.SaveChangesAsync();
                Console.WriteLine($"Apparel save result: {apparelSaveResult}");

                //COLOURS BRIDGING ENTITY
                var apparelColors = await _colourRepository.GetColorsByApparelIdAsync(apparelId);
                foreach (var apparelColor in apparelColors)
                {
                    _colourRepository.Remove(apparelColor);
                }

                // Save changes for deleting the associated color entries
                var colorSaveResult = await _colourRepository.SaveChangesAsync();
                Console.WriteLine($"Color save result: {colorSaveResult}");

                foreach (var colorId in avm.ApparelColourIds)
                {
                    var apparelColor = new ApparelColour_Apparel
                    {
                        ApparelId = apparelId, // The existing apparel ID
                        ApparelColourId = colorId
                    };
                    _colourRepository.Add(apparelColor);
                }

                var newcolorSaveResult = await _colourRepository.SaveChangesAsync();
                Console.WriteLine($"Color save result: {newcolorSaveResult}");
                //COLOURS BRIDGING ENTITY


                //COLOURS BRIDGING ENTITY
                var apparelSizes = await _sizeRepository.GetSizesByApparelIdAsync(apparelId);
                foreach (var apparelSize in apparelSizes)
                {
                    _sizeRepository.Remove(apparelSize);
                }

                // Save changes for deleting the associated color entries
                var sizeSaveResult = await _sizeRepository.SaveChangesAsync();
                Console.WriteLine($"Size save result: {sizeSaveResult}");

                foreach (var sizeId in avm.ApparelSizeIds)
                {
                    var apparelSize = new ApparelSize_Apparel
                    {
                        ApparelId = apparelId, // The existing apparel ID
                        ApparelSizeId = sizeId
                    };
                    _colourRepository.Add(apparelSize);
                }

                var newsizeSaveResult = await _sizeRepository.SaveChangesAsync();
                Console.WriteLine($"Color save result: {newcolorSaveResult}");
                //COLOURS BRIDGING ENTITY


                if (apparelSaveResult || colorSaveResult || newcolorSaveResult || newsizeSaveResult || sizeSaveResult)
                {
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return StatusCode(500, "Internal Server Error. Please contact support.");
            }

            return BadRequest("Your request is invalid.");
        }


        [HttpDelete]
        [Route("DeleteApparel/{apparelId}")]
        public async Task<IActionResult> DeleteApparel(int apparelId)
        {
            try
            {
                // Fetch the existing apparel item
                var existingApparel = await _apparelRepository.GetApparelAsync(apparelId);
                if (existingApparel == null) return NotFound($"Apparel doesn't exist");

                // Fetch and delete associated color entries from the bridge entity
                var apparelColors = await _colourRepository.GetColorsByApparelIdAsync(apparelId);
                foreach (var apparelColor in apparelColors)
                {
                    _colourRepository.Remove(apparelColor);
                }

                // Save changes for deleting the associated color entries
                await _colourRepository.SaveChangesAsync();

                // Delete the apparel item
                _apparelRepository.Delete(existingApparel);

                // Save changes for deleting the apparel item
                if (await _apparelRepository.SaveChangesAsync())
                {
                    return Ok(existingApparel);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }

            return BadRequest("Your request is invalid");
        }






    }
}
