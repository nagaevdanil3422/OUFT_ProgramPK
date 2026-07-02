using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Models;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

using WordDocument = DocumentFormat.OpenXml.Wordprocessing.Document;
using WordBody = DocumentFormat.OpenXml.Wordprocessing.Body;
using WordParagraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using WordRun = DocumentFormat.OpenXml.Wordprocessing.Run;
using WordText = DocumentFormat.OpenXml.Wordprocessing.Text;
using OpenXmlDocument = DocumentFormat.OpenXml.Packaging.WordprocessingDocument;
using OpenXmlDocumentType = DocumentFormat.OpenXml.WordprocessingDocumentType;

namespace OUFT.PriemComission.Services
{
    public class OrderResult
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
    }

    public class RatingService : IRatingService
    {
        private readonly CollegeDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public RatingService(CollegeDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IEnumerable<RatingResultDto>> CalculateRatingAsync(int specialtyId)
        {
            // Загружаем все заявления для специальности с льготами
            var applications = await _context.Applications
                .Include(a => a.Abiturient)
                .Include(a => a.Specialty)
                .Include(a => a.ApplicationBenefits)      // 👈 Добавляем льготы
                    .ThenInclude(b => b.BenefitCategory)  // 👈 Добавляем категории льгот
                .Where(a => a.SpecialtyId == specialtyId && a.Status == ApplicationStatus.Active)
                .ToListAsync();

            var results = new List<RatingResultDto>();
            int place = 1;

            foreach (var app in applications)
            {
                decimal totalScore = 0;

                // 1. Средний балл аттестата
                if (app.AverageScore.HasValue)
                {
                    totalScore += app.AverageScore.Value * 10;
                }

                // 2. Индивидуальные достижения
                totalScore += app.IndividualAchievements;

                // 3. Оригинал аттестата (+2 балла)
                if (app.HasOriginalCertificate)
                {
                    totalScore += 2;
                }

                // 4. 👇 БОНУСЫ ЗА ЛЬГОТЫ (все автоматически подтверждены)
                if (app.ApplicationBenefits != null && app.ApplicationBenefits.Any())
                {
                    foreach (var benefit in app.ApplicationBenefits)
                    {
                        if (benefit.BenefitCategory != null)
                        {
                            totalScore += benefit.BenefitCategory.BonusPoints;
                            Console.WriteLine($"Добавлен бонус за льготу: {benefit.BenefitCategory.Name} +{benefit.BenefitCategory.BonusPoints}");
                        }
                    }
                }

                // Сохраняем итоговый балл в базу
                app.TotalRatingScore = totalScore;

                bool hasOriginal = app.HasOriginalCertificate;

                results.Add(new RatingResultDto
                {
                    Place = place,
                    FullName = $"{app.Abiturient?.LastName} {app.Abiturient?.FirstName} {app.Abiturient?.Patronymic}",
                    TotalScore = totalScore,
                    IsOriginal = hasOriginal,
                    IsRecommended = false
                });

                place++;
            }

            // Сохраняем изменения в базе
            await _context.SaveChangesAsync();

            // Сортировка: по убыванию балла, потом по наличию оригинала
            results = results
                .OrderByDescending(r => r.TotalScore)
                .ThenByDescending(r => r.IsOriginal)
                .ToList();

            // Обновляем места после сортировки
            for (int i = 0; i < results.Count; i++)
            {
                results[i].Place = i + 1;
            }

            // Определяем рекомендованных к зачислению
            var specialty = await _context.Specialties.FindAsync(specialtyId);
            if (specialty != null)
            {
                int places = specialty.BudgetPlaces > 0 ? specialty.BudgetPlaces : specialty.PaidPlaces;
                for (int i = 0; i < Math.Min(places, results.Count); i++)
                {
                    results[i].IsRecommended = true;
                }
            }

            return results;
        }

        public async Task<OrderResult> GenerateEnrollmentOrderAsync(int specialtyId)
        {
            var rating = await CalculateRatingAsync(specialtyId);
            var recommended = rating.Where(r => r.IsRecommended).ToList();
            var specialty = await _context.Specialties.FindAsync(specialtyId);

            if (recommended.Count == 0 || specialty == null)
                throw new Exception("Нет рекомендованных абитуриентов или специальность не найдена");

            string documentsPath = Path.Combine(_webHostEnvironment.WebRootPath, "documents", "orders");
            if (!Directory.Exists(documentsPath))
                Directory.CreateDirectory(documentsPath);

            string fileName = $"Приказ_о_зачислении_{specialty.Code}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
            string filePath = Path.Combine(documentsPath, fileName);

            using (var document = OpenXmlDocument.Create(filePath, OpenXmlDocumentType.Document))
            {
                var mainPart = document.AddMainDocumentPart();
                mainPart.Document = new WordDocument();
                var body = mainPart.Document.AppendChild(new WordBody());

                var title = body.AppendChild(new WordParagraph());
                var run = title.AppendChild(new WordRun());
                run.AppendChild(new WordText($"Приказ о зачислении на специальность {specialty.Code} - {specialty.Name}"));

                body.AppendChild(new WordParagraph());

                var orderText = body.AppendChild(new WordParagraph());
                run = orderText.AppendChild(new WordRun());
                run.AppendChild(new WordText("На основании протокола приемной комиссии ПРИКАЗЫВАЮ:"));

                body.AppendChild(new WordParagraph());

                int counter = 1;
                foreach (var item in recommended)
                {
                    var listItem = body.AppendChild(new WordParagraph());
                    run = listItem.AppendChild(new WordRun());
                    run.AppendChild(new WordText($"{counter}. {item.FullName} - рейтинговый балл: {item.TotalScore:F2}"));
                    counter++;
                }

                body.AppendChild(new WordParagraph());

                var signature = body.AppendChild(new WordParagraph());
                run = signature.AppendChild(new WordRun());
                run.AppendChild(new WordText($"Дата: {DateTime.Now:dd.MM.yyyy}"));
                run.AppendChild(new WordText($"    Директор: ______________"));

                mainPart.Document.Save();
            }

            // Обновление статусов заявлений
            var applications = await _context.Applications
                .Include(a => a.Abiturient)
                .Where(a => a.SpecialtyId == specialtyId)
                .ToListAsync();

            var recommendedFullNames = recommended.Select(r => r.FullName).ToHashSet();

            foreach (var app in applications)
            {
                if (app.Abiturient != null)
                {
                    string fullName = $"{app.Abiturient.LastName} {app.Abiturient.FirstName} {app.Abiturient.Patronymic}";
                    if (recommendedFullNames.Contains(fullName))
                    {
                        app.Status = ApplicationStatus.Enrolled;
                    }
                    else if (app.Status == ApplicationStatus.Active)
                    {
                        app.Status = ApplicationStatus.Rejected;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return new OrderResult
            {
                FilePath = filePath,
                FileName = fileName,
                FileUrl = $"/documents/orders/{fileName}"
            };
        }
    }
}