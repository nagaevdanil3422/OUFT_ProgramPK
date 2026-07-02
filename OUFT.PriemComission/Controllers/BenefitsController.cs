using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class BenefitsController : ControllerBase
    {
        private readonly CollegeDbContext _context;

        public BenefitsController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _context.BenefitCategories
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.Code)
                    .Select(b => new BenefitCategoryDto
                    {
                        Id = b.Id,
                        Code = b.Code,
                        Name = b.Name,
                        Description = b.Description,
                        BonusPoints = b.BonusPoints,
                        RequiresDocument = b.RequiresDocument,
                        IsActive = b.IsActive
                    })
                    .ToListAsync();

                return Ok(categories);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("application/{applicationId}")]
        public async Task<IActionResult> GetApplicationBenefits(int applicationId)
        {
            try
            {
                var benefits = await _context.ApplicationBenefits
                    .Where(b => b.ApplicationId == applicationId)
                    .Select(b => new ApplicationBenefitDto
                    {
                        Id = b.Id,
                        ApplicationId = b.ApplicationId,
                        BenefitCategoryId = b.BenefitCategoryId,
                        BenefitCategoryName = b.BenefitCategory != null ? b.BenefitCategory.Name : null,
                        BonusPoints = b.BenefitCategory != null ? b.BenefitCategory.BonusPoints : 0,
                        Status = b.Status.ToString(),
                        DocumentNumber = b.DocumentNumber,
                        DocumentDate = b.DocumentDate,
                        DocumentIssuedBy = b.DocumentIssuedBy,
                        Note = b.Note,
                        VerifiedDate = b.VerifiedDate,
                        VerifiedBy = b.VerifiedBy
                    })
                    .ToListAsync();

                return Ok(benefits);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("application")]
        public async Task<IActionResult> AddApplicationBenefit([FromBody] ApplicationBenefitCreateDto dto)
        {
            try
            {
                var existing = await _context.ApplicationBenefits
                    .FirstOrDefaultAsync(b => b.ApplicationId == dto.ApplicationId && b.BenefitCategoryId == dto.BenefitCategoryId);

                if (existing != null)
                    return BadRequest("Эта льгота уже добавлена к заявлению");

                var benefit = new ApplicationBenefit
                {
                    ApplicationId = dto.ApplicationId,
                    BenefitCategoryId = dto.BenefitCategoryId,
                    DocumentNumber = dto.DocumentNumber,
                    DocumentDate = dto.DocumentDate,
                    DocumentIssuedBy = dto.DocumentIssuedBy,
                    Note = dto.Note,
                    Status = BenefitStatus.Verified,
                    VerifiedDate = DateTime.Now,
                    VerifiedBy = "Система (автоматически)"
                };

                _context.ApplicationBenefits.Add(benefit);
                await _context.SaveChangesAsync();

                // Пересчитываем рейтинг
                await RecalculateApplicationRating(dto.ApplicationId);

                var result = new ApplicationBenefitDto
                {
                    Id = benefit.Id,
                    ApplicationId = benefit.ApplicationId,
                    BenefitCategoryId = benefit.BenefitCategoryId,
                    BenefitCategoryName = benefit.BenefitCategory != null ? benefit.BenefitCategory.Name : null,
                    BonusPoints = benefit.BenefitCategory != null ? benefit.BenefitCategory.BonusPoints : 0,
                    Status = benefit.Status.ToString(),
                    DocumentNumber = benefit.DocumentNumber,
                    DocumentDate = benefit.DocumentDate,
                    DocumentIssuedBy = benefit.DocumentIssuedBy,
                    Note = benefit.Note,
                    VerifiedDate = benefit.VerifiedDate,
                    VerifiedBy = benefit.VerifiedBy
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("application/{id}")]
        public async Task<IActionResult> DeleteApplicationBenefit(int id)
        {
            try
            {
                var benefit = await _context.ApplicationBenefits.FindAsync(id);
                if (benefit == null)
                    return NotFound("Льгота не найдена");

                var applicationId = benefit.ApplicationId;
                _context.ApplicationBenefits.Remove(benefit);
                await _context.SaveChangesAsync();

                await RecalculateApplicationRating(applicationId);

                return Ok(new { message = "Льгота удалена" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        private async Task RecalculateApplicationRating(int applicationId)
        {
            try
            {
                var application = await _context.Applications
                    .Include(a => a.ApplicationBenefits)
                        .ThenInclude(b => b.BenefitCategory)
                    .FirstOrDefaultAsync(a => a.Id == applicationId);

                if (application == null) return;

                decimal totalScore = 0;

                if (application.AverageScore.HasValue)
                {
                    totalScore += application.AverageScore.Value * 10;
                }

                totalScore += application.IndividualAchievements;

                if (application.HasOriginalCertificate)
                {
                    totalScore += 2;
                }

                if (application.ApplicationBenefits != null)
                {
                    foreach (var benefit in application.ApplicationBenefits)
                    {
                        if (benefit.BenefitCategory != null)
                        {
                            totalScore += benefit.BenefitCategory.BonusPoints;
                            Console.WriteLine($"Пересчет: добавлен бонус за льготу {benefit.BenefitCategory.Name} +{benefit.BenefitCategory.BonusPoints}");
                        }
                    }
                }

                application.TotalRatingScore = totalScore;
                await _context.SaveChangesAsync();

                Console.WriteLine($"Рейтинг заявления {applicationId} пересчитан: {totalScore}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при пересчете рейтинга: {ex.Message}");
            }
        }
    }
}