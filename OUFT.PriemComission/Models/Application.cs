using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OUFT.PriemComission.Models
{
    public class Application
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Дата подачи заявления")]
        public DateTime ApplicationDate { get; set; } = DateTime.Now;

        [Display(Name = "Средний балл аттестата")]
        public decimal? AverageScore { get; set; }

        [Display(Name = "Сумма баллов ЕГЭ")]
        public int? EgeTotalScore { get; set; }

        [Display(Name = "Индивидуальные достижения")]
        public int IndividualAchievements { get; set; }

        [Display(Name = "Общий рейтинговый балл")]
        public decimal? TotalRatingScore { get; set; }

        [Display(Name = "Статус заявления")]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Active;

        [Display(Name = "Оригинал аттестата")]
        public bool HasOriginalCertificate { get; set; } = false;

        // ===== ПОЛЯ ДЛЯ АТТЕСТАТА =====
        [Display(Name = "Серия аттестата")]
        public string? CertificateSeries { get; set; }

        [Display(Name = "Номер аттестата")]
        public string? CertificateNumber { get; set; }

        [Display(Name = "Кем выдан аттестат")]
        public string? CertificateIssuedBy { get; set; }

        [Display(Name = "Дата выдачи аттестата")]
        public DateTime? CertificateIssueDate { get; set; }

        // Внешние ключи
        public int AbiturientId { get; set; }
        [ForeignKey("AbiturientId")]
        public virtual Abiturient? Abiturient { get; set; }

        public int SpecialtyId { get; set; }
        [ForeignKey("SpecialtyId")]
        public virtual Specialty? Specialty { get; set; }

        // Документы
        public virtual ICollection<Document>? Documents { get; set; }

        // ===== ЛЬГОТЫ =====
        public virtual ICollection<ApplicationBenefit>? ApplicationBenefits { get; set; }
    }

    public enum ApplicationStatus
    {
        [Display(Name = "Активное")]
        Active,
        [Display(Name = "Зачислен")]
        Enrolled,
        [Display(Name = "Отказ")]
        Rejected,
        [Display(Name = "Рекомендован к зачислению")]
        Recommended
    }
}