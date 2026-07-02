using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Models;
using OUFT.PriemComission.Services;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace OUFT.PriemComission.Controllers
{
    [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class AbiturientsController : ControllerBase
    {
        private readonly IAbiturientService _abiturientService;
        private readonly CollegeDbContext _context;

        public AbiturientsController(IAbiturientService abiturientService, CollegeDbContext context)
        {
            _abiturientService = abiturientService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var abiturients = await _abiturientService.GetAllAbiturientsAsync();
            return Ok(abiturients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var abiturient = await _abiturientService.GetAbiturientByIdAsync(id);
            if (abiturient == null)
                return NotFound($"Абитуриент с ID {id} не найден");
            return Ok(abiturient);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AbiturientCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _abiturientService.CreateAbiturientAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AbiturientCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _abiturientService.UpdateAbiturientAsync(id, dto);
            if (result == null)
                return NotFound($"Абитуриент с ID {id} не найден");
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _abiturientService.DeleteAbiturientAsync(id);
            if (!result)
                return NotFound($"Абитуриент с ID {id} не найден");
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            var results = await _abiturientService.SearchAbiturientsAsync(q);
            return Ok(results);
        }

        [HttpDelete("clear-all")]
        public async Task<IActionResult> ClearAll()
        {
            try
            {
                var result = await _abiturientService.ClearAllDataAsync();
                return Ok(new { message = "Все данные успешно очищены" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ========== ЭКСПОРТ В EXCEL (ОБНОВЛЕННЫЙ) ==========
        [HttpGet("export-excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var applications = await _context.Applications
                .Include(a => a.Abiturient)
                .Include(a => a.Specialty)
                .ToListAsync();

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Абитуриенты");

                // ===== ЗАГОЛОВКИ =====
                string[] headers = {
                    "№",
                    "Дата подачи заявления",
                    "Шифр",
                    "Ф",
                    "И",
                    "О",
                    "Дата рождения",
                    "Серия паспорта",
                    "Номер паспорта",
                    "Кем выдан",
                    "Дата выдачи",
                    "Прописка",
                    "СНИЛС",
                    "Аттестат/диплом (копия/оригинал)",
                    "Номер",
                    "Кем выдан",
                    "Дата выдачи",
                    "Средний балл",
                    "Примечание"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    worksheet.Cells[1, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }

                int row = 2;
                int rowNumber = 1;

                foreach (var app in applications)
                {
                    var a = app.Abiturient;
                    var s = app.Specialty;

                    worksheet.Cells[row, 1].Value = rowNumber;
                    worksheet.Cells[row, 2].Value = app.ApplicationDate.ToShortDateString();
                    worksheet.Cells[row, 3].Value = s?.Code;
                    worksheet.Cells[row, 4].Value = a?.LastName;
                    worksheet.Cells[row, 5].Value = a?.FirstName;
                    worksheet.Cells[row, 6].Value = a?.Patronymic;
                    worksheet.Cells[row, 7].Value = a?.BirthDate.ToShortDateString();
                    worksheet.Cells[row, 8].Value = a?.PassportSeries;
                    worksheet.Cells[row, 9].Value = a?.PassportNumber;
                    worksheet.Cells[row, 10].Value = a?.PassportIssuedBy;
                    worksheet.Cells[row, 11].Value = a?.PassportIssueDate?.ToShortDateString();
                    worksheet.Cells[row, 12].Value = a?.RegistrationAddress;
                    worksheet.Cells[row, 13].Value = a?.Snils;
                    worksheet.Cells[row, 14].Value = app.HasOriginalCertificate ? "Оригинал" : "Копия";
                    worksheet.Cells[row, 15].Value = app.CertificateNumber;
                    worksheet.Cells[row, 16].Value = app.CertificateIssuedBy;
                    worksheet.Cells[row, 17].Value = app.CertificateIssueDate?.ToShortDateString();
                    worksheet.Cells[row, 18].Value = app.AverageScore;
                    worksheet.Cells[row, 19].Value = a?.Note;

                    row++;
                    rowNumber++;
                }

                // Автоподбор ширины
                for (int i = 1; i <= headers.Length; i++)
                {
                    worksheet.Cells[1, i].AutoFitColumns();
                    worksheet.Column(i).AutoFit();
                }

                // Границы для всех ячеек
                var range = worksheet.Cells[1, 1, row - 1, headers.Length];
                range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                range.Style.Border.Right.Style = ExcelBorderStyle.Thin;

                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                           $"Абитуриенты_{DateTime.Now:yyyyMMdd}.xlsx");
            }
        }
    }
}