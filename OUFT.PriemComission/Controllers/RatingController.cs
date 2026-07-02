using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OUFT.PriemComission.Services;

namespace OUFT.PriemComission.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet("calculate/{specialtyId}")]
        public async Task<IActionResult> CalculateRating(int specialtyId)
        {
            try
            {
                var rating = await _ratingService.CalculateRatingAsync(specialtyId);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("generate-order/{specialtyId}")]
        public async Task<IActionResult> GenerateOrder(int specialtyId)
        {
            try
            {
                var result = await _ratingService.GenerateEnrollmentOrderAsync(specialtyId);
                return Ok(new
                {
                    success = true,
                    message = "Приказ успешно создан",
                    filePath = result.FilePath,
                    fileName = result.FileName,
                    fileUrl = result.FileUrl
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}