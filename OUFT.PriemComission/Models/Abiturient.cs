using System.ComponentModel.DataAnnotations;

namespace OUFT.PriemComission.Models
{
    public class Abiturient
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Имя")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Отчество")]
        public string? Patronymic { get; set; }

        [Required]
        [Display(Name = "Дата рождения")]
        public DateTime BirthDate { get; set; }

        [Display(Name = "Серия паспорта")]
        public string? PassportSeries { get; set; }

        [Display(Name = "Номер паспорта")]
        public string? PassportNumber { get; set; }

        [Display(Name = "Кем выдан паспорт")]
        public string? PassportIssuedBy { get; set; }

        [Display(Name = "Дата выдачи паспорта")]
        public DateTime? PassportIssueDate { get; set; }

        [Display(Name = "Адрес регистрации (прописка)")]
        public string? RegistrationAddress { get; set; }

        [Display(Name = "СНИЛС")]
        public string? Snils { get; set; }

        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Примечание")]
        public string? Note { get; set; }

        // Навигационное свойство
        public virtual ICollection<Application>? Applications { get; set; }
    }
}