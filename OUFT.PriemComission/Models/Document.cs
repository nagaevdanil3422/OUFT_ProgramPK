using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// 👇 ВАЖНО: явно указываем пространство имен для модели
namespace OUFT.PriemComission.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]
        public DocumentType DocType { get; set; }

        [Display(Name = "Серия")]
        public string? Series { get; set; }

        [Display(Name = "Номер")]
        public string? Number { get; set; }

        [Display(Name = "Кем выдан")]
        public string? IssuedBy { get; set; }

        [Display(Name = "Дата выдачи")]
        public DateTime? IssueDate { get; set; }

        [Display(Name = "Оригинал/копия")]
        public bool IsOriginal { get; set; }

        [Display(Name = "Дата добавления")]
        public DateTime AddedDate { get; set; } = DateTime.Now;

        public int ApplicationId { get; set; }
        [ForeignKey("ApplicationId")]
        public virtual Application? Application { get; set; }
    }

    public enum DocumentType
    {
        [Display(Name = "Паспорт")]
        Passport,
        [Display(Name = "Аттестат")]
        Certificate,
        [Display(Name = "Диплом")]
        Diploma,
        [Display(Name = "СНИЛС")]
        Snils,
        [Display(Name = "Медицинская справка")]
        MedicalCertificate,
        [Display(Name = "Фотография")]
        Photo
    }
}