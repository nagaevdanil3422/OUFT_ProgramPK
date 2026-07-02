using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Controllers
{
    // 👇 Разрешаем и Admin, и Employee
    [Authorize(Roles = "Admin,Employee")]
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly CollegeDbContext _context;

        public AuditController(CollegeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetLogs([FromQuery] int limit = 100)
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(limit)
                .ToListAsync();

            return Ok(logs);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllLogs()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();

            return Ok(logs);
        }

        [HttpPost]
        public async Task<IActionResult> AddLog([FromBody] AuditLog log)
        {
            log.Timestamp = DateTime.Now;
            log.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
            return Ok(log);
        }

        // 👇 ТОЛЬКО ДЛЯ АДМИНИСТРАТОРА
        [Authorize(Roles = "Admin")]
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearLogs()
        {
            var logs = await _context.AuditLogs.ToListAsync();
            _context.AuditLogs.RemoveRange(logs);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Журнал очищен" });
        }

        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _context.AuditLogs.CountAsync();
            return Ok(new { Count = count });
        }
    }
}