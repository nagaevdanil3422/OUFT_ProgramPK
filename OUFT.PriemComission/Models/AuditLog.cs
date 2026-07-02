using System.ComponentModel.DataAnnotations;

namespace OUFT.PriemComission.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Action { get; set; } = string.Empty;

        public string? EntityType { get; set; }

        public int? EntityId { get; set; }

        public string? Details { get; set; }

        public string? IpAddress { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}