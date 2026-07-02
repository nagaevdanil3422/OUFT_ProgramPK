using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Services
{
    public class AbiturientService : IAbiturientService
    {
        private readonly CollegeDbContext _context;

        public AbiturientService(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AbiturientListDto>> GetAllAbiturientsAsync()
        {
            var abiturients = await _context.Abiturients
                .Include(a => a.Applications)
                .ToListAsync();

            // 👇 Логирование для отладки
            Console.WriteLine($"Найдено абитуриентов: {abiturients.Count}");
            foreach (var a in abiturients)
            {
                Console.WriteLine($"Абитуриент: {a.LastName} {a.FirstName}, Заявлений: {a.Applications?.Count ?? 0}");
            }

            return abiturients.Select(a => new AbiturientListDto
            {
                Id = a.Id,
                FullName = $"{a.LastName} {a.FirstName} {a.Patronymic}".Trim(),
                Phone = a.Phone,
                ApplicationsCount = a.Applications?.Count ?? 0,
                CreatedAt = DateTime.Now
            });
        }

        public async Task<AbiturientDto?> GetAbiturientByIdAsync(int id)
        {
            var abiturient = await _context.Abiturients
                .Include(a => a.Applications)
                    .ThenInclude(app => app.Specialty)
                .Include(a => a.Applications)
                    .ThenInclude(app => app.Documents)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (abiturient == null) return null;

            return new AbiturientDto
            {
                Id = abiturient.Id,
                FullName = $"{abiturient.LastName} {abiturient.FirstName} {abiturient.Patronymic}".Trim(),
                BirthDate = abiturient.BirthDate,
                Phone = abiturient.Phone,
                Email = abiturient.Email,
                Snils = abiturient.Snils,
                RegistrationAddress = abiturient.RegistrationAddress,
                PassportSeries = abiturient.PassportSeries,
                PassportNumber = abiturient.PassportNumber,
                PassportIssuedBy = abiturient.PassportIssuedBy,
                PassportIssueDate = abiturient.PassportIssueDate,
                Note = abiturient.Note,
                Applications = abiturient.Applications?.Select(app => new ApplicationDto
                {
                    Id = app.Id,
                    ApplicationDate = app.ApplicationDate,
                    SpecialtyName = app.Specialty?.Name ?? "Не указана",
                    StudyForm = app.Specialty?.StudyForm ?? "Не указана",
                    AverageScore = app.AverageScore,
                    TotalRatingScore = app.TotalRatingScore,
                    Status = app.Status.ToString(),
                    HasOriginalCertificate = app.HasOriginalCertificate,
                    Documents = app.Documents?.Select(d => new DocumentDto
                    {
                        Id = d.Id,
                        DocumentType = d.DocType.ToString(),
                        Series = d.Series,
                        Number = d.Number,
                        IssuedBy = d.IssuedBy,
                        IssueDate = d.IssueDate,
                        IsOriginal = d.IsOriginal
                    }).ToList()
                }).ToList()
            };
        }

        public async Task<AbiturientDto> CreateAbiturientAsync(AbiturientCreateDto dto)
        {
            var abiturient = new Abiturient
            {
                LastName = dto.LastName,
                FirstName = dto.FirstName,
                Patronymic = dto.Patronymic,
                BirthDate = dto.BirthDate,
                PassportSeries = dto.PassportSeries,
                PassportNumber = dto.PassportNumber,
                PassportIssuedBy = dto.PassportIssuedBy,
                PassportIssueDate = dto.PassportIssueDate,
                RegistrationAddress = dto.RegistrationAddress,
                Snils = dto.Snils,
                Phone = dto.Phone,
                Email = dto.Email,
                Note = dto.Note
            };

            _context.Abiturients.Add(abiturient);
            await _context.SaveChangesAsync();

            var created = await GetAbiturientByIdAsync(abiturient.Id);
            if (created == null)
                throw new Exception("Не удалось создать абитуриента");

            return created;
        }

        public async Task<AbiturientDto?> UpdateAbiturientAsync(int id, AbiturientCreateDto dto)
        {
            var abiturient = await _context.Abiturients.FindAsync(id);
            if (abiturient == null) return null;

            abiturient.LastName = dto.LastName;
            abiturient.FirstName = dto.FirstName;
            abiturient.Patronymic = dto.Patronymic;
            abiturient.BirthDate = dto.BirthDate;
            abiturient.PassportSeries = dto.PassportSeries;
            abiturient.PassportNumber = dto.PassportNumber;
            abiturient.PassportIssuedBy = dto.PassportIssuedBy;
            abiturient.PassportIssueDate = dto.PassportIssueDate;
            abiturient.RegistrationAddress = dto.RegistrationAddress;
            abiturient.Snils = dto.Snils;
            abiturient.Phone = dto.Phone;
            abiturient.Email = dto.Email;
            abiturient.Note = dto.Note;

            await _context.SaveChangesAsync();

            return await GetAbiturientByIdAsync(id);
        }

        public async Task<bool> DeleteAbiturientAsync(int id)
        {
            var abiturient = await _context.Abiturients
                .Include(a => a.Applications)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (abiturient == null) return false;

            // Удаляем связанные заявления (они удалятся каскадно)
            _context.Abiturients.Remove(abiturient);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AbiturientListDto>> SearchAbiturientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAbiturientsAsync();

            var query = _context.Abiturients
                .Include(a => a.Applications)
                .Where(a =>
                    a.LastName.Contains(searchTerm) ||
                    a.FirstName.Contains(searchTerm) ||
                    (a.Patronymic != null && a.Patronymic.Contains(searchTerm)) ||
                    (a.Phone != null && a.Phone.Contains(searchTerm)) ||
                    (a.Snils != null && a.Snils.Contains(searchTerm)));

            var results = await query.ToListAsync();

            return results.Select(a => new AbiturientListDto
            {
                Id = a.Id,
                FullName = $"{a.LastName} {a.FirstName} {a.Patronymic}".Trim(),
                Phone = a.Phone,
                ApplicationsCount = a.Applications?.Count ?? 0,
                CreatedAt = DateTime.Now
            });
        }

        public async Task<bool> ClearAllDataAsync()
        {
            try
            {
                // Сначала удаляем все заявления
                var applications = await _context.Applications.ToListAsync();
                if (applications.Any())
                {
                    _context.Applications.RemoveRange(applications);
                }

                // Потом удаляем всех абитуриентов
                var abiturients = await _context.Abiturients.ToListAsync();
                if (abiturients.Any())
                {
                    _context.Abiturients.RemoveRange(abiturients);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке: {ex.Message}");
                return false;
            }
        }
    }
}