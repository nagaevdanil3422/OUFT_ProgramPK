using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly CollegeDbContext _context;

        public ReportsController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var totalAbiturients = await _context.Abiturients.CountAsync();
            var totalApplications = await _context.Applications.CountAsync();
            var enrolled = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Enrolled);
            var recommended = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Recommended);
            var active = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Active);
            var rejected = await _context.Applications.CountAsync(a => a.Status == ApplicationStatus.Rejected);

            var specialties = await _context.Specialties
                .Include(s => s.Applications)
                .ToListAsync();

            var specialtyStats = specialties.Select(s => new
            {
                s.Id,
                s.Code,
                s.Name,
                s.Department,
                s.StudyForm,
                s.BudgetPlaces,
                s.PaidPlaces,
                ApplicationsCount = s.Applications?.Count ?? 0,
                EnrolledCount = s.Applications?.Count(a => a.Status == ApplicationStatus.Enrolled) ?? 0,
                RecommendedCount = s.Applications?.Count(a => a.Status == ApplicationStatus.Recommended) ?? 0,
                ActiveCount = s.Applications?.Count(a => a.Status == ApplicationStatus.Active) ?? 0,
                RejectedCount = s.Applications?.Count(a => a.Status == ApplicationStatus.Rejected) ?? 0
            }).ToList();

            return Ok(new
            {
                TotalAbiturients = totalAbiturients,
                TotalApplications = totalApplications,
                Enrolled = enrolled,
                Recommended = recommended,
                Active = active,
                Rejected = rejected,
                SpecialtyStats = specialtyStats
            });
        }

        [HttpGet("specialty/{specialtyId}")]
        public async Task<IActionResult> GetSpecialtyReport(int specialtyId)
        {
            var specialty = await _context.Specialties
                .Include(s => s.Applications)
                    .ThenInclude(a => a.Abiturient)
                .FirstOrDefaultAsync(s => s.Id == specialtyId);

            if (specialty == null)
                return NotFound("Специальность не найдена");

            var applications = specialty.Applications?.ToList() ?? new List<Application>();

            return Ok(new
            {
                SpecialtyName = specialty.Name,
                SpecialtyCode = specialty.Code,
                BudgetPlaces = specialty.BudgetPlaces,
                PaidPlaces = specialty.PaidPlaces,
                TotalApplications = applications.Count,
                Enrolled = applications.Count(a => a.Status == ApplicationStatus.Enrolled),
                Recommended = applications.Count(a => a.Status == ApplicationStatus.Recommended),
                Active = applications.Count(a => a.Status == ApplicationStatus.Active),
                Rejected = applications.Count(a => a.Status == ApplicationStatus.Rejected),
                Abiturients = applications.Select(a => new
                {
                    a.Abiturient?.LastName,
                    a.Abiturient?.FirstName,
                    a.Abiturient?.Patronymic,
                    a.AverageScore,
                    a.TotalRatingScore,
                    a.HasOriginalCertificate,
                    Status = a.Status.ToString()
                })
            });
        }
    }
}