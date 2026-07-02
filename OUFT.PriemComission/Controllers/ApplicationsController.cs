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
    public class ApplicationsController : ControllerBase
    {
        private readonly CollegeDbContext _context;

        public ApplicationsController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var applications = await _context.Applications
                    .Include(a => a.Abiturient)
                    .Include(a => a.Specialty)
                    .Select(a => new ApplicationDto
                    {
                        Id = a.Id,
                        ApplicationDate = a.ApplicationDate,
                        SpecialtyName = a.Specialty != null ? $"{a.Specialty.Code} - {a.Specialty.Name}" : "Не указана",
                        StudyForm = a.Specialty != null ? a.Specialty.StudyForm : "Не указана",
                        AverageScore = a.AverageScore,
                        TotalRatingScore = a.TotalRatingScore,
                        Status = a.Status.ToString(),
                        HasOriginalCertificate = a.HasOriginalCertificate,
                        CertificateSeries = a.CertificateSeries,
                        CertificateNumber = a.CertificateNumber,
                        CertificateIssuedBy = a.CertificateIssuedBy,
                        CertificateIssueDate = a.CertificateIssueDate,
                        AbiturientFullName = a.Abiturient != null ? $"{a.Abiturient.LastName} {a.Abiturient.FirstName} {a.Abiturient.Patronymic}" : "Не указан"
                    })
                    .ToListAsync();

                return Ok(applications);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var application = await _context.Applications
                .Include(a => a.Abiturient)
                .Include(a => a.Specialty)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
                return NotFound($"Заявление с ID {id} не найдено");

            return Ok(new
            {
                application.Id,
                application.AbiturientId,
                application.SpecialtyId,
                application.ApplicationDate,
                application.AverageScore,
                application.EgeTotalScore,
                application.IndividualAchievements,
                application.TotalRatingScore,
                application.HasOriginalCertificate,
                application.CertificateSeries,
                application.CertificateNumber,
                application.CertificateIssuedBy,
                application.CertificateIssueDate,
                Status = application.Status.ToString(),
                AbiturientFullName = application.Abiturient != null ? $"{application.Abiturient.LastName} {application.Abiturient.FirstName} {application.Abiturient.Patronymic}" : "Не указан",
                SpecialtyName = application.Specialty != null ? $"{application.Specialty.Code} - {application.Specialty.Name}" : "Не указана"
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ApplicationCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var application = new Application
            {
                AbiturientId = dto.AbiturientId,
                SpecialtyId = dto.SpecialtyId,
                AverageScore = dto.AverageScore,
                EgeTotalScore = dto.EgeTotalScore,
                IndividualAchievements = dto.IndividualAchievements,
                HasOriginalCertificate = dto.HasOriginalCertificate,
                CertificateSeries = dto.CertificateSeries,
                CertificateNumber = dto.CertificateNumber,
                CertificateIssuedBy = dto.CertificateIssuedBy,
                CertificateIssueDate = dto.CertificateIssueDate,
                ApplicationDate = DateTime.Now,
                Status = ApplicationStatus.Active
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateApplicationDto dto)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null)
                return NotFound($"Заявление с ID {id} не найдено");

            application.AbiturientId = dto.AbiturientId;
            application.SpecialtyId = dto.SpecialtyId;
            application.AverageScore = dto.AverageScore;
            application.EgeTotalScore = dto.EgeTotalScore;
            application.IndividualAchievements = dto.IndividualAchievements;
            application.HasOriginalCertificate = dto.HasOriginalCertificate;
            application.CertificateSeries = dto.CertificateSeries;
            application.CertificateNumber = dto.CertificateNumber;
            application.CertificateIssuedBy = dto.CertificateIssuedBy;
            application.CertificateIssueDate = dto.CertificateIssueDate;

            await _context.SaveChangesAsync();

            return Ok(application);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var application = await _context.Applications.FindAsync(id);
            if (application == null)
                return NotFound($"Заявление с ID {id} не найдено");

            _context.Applications.Remove(application);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class UpdateApplicationDto
    {
        public int AbiturientId { get; set; }
        public int SpecialtyId { get; set; }
        public decimal? AverageScore { get; set; }
        public int? EgeTotalScore { get; set; }
        public int IndividualAchievements { get; set; }
        public bool HasOriginalCertificate { get; set; }
        public string? CertificateSeries { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CertificateIssuedBy { get; set; }
        public DateTime? CertificateIssueDate { get; set; }
    }
}