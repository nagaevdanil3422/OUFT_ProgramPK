using System.ComponentModel.DataAnnotations;

namespace OUFT.PriemComission.Models
{
    public class Specialty
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Код специальности")]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Название специальности")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Отделение")]
        public string Department { get; set; } = string.Empty;

        [Display(Name = "Форма обучения")]
        public string StudyForm { get; set; } = string.Empty;

        [Display(Name = "Бюджетных мест")]
        public int BudgetPlaces { get; set; }

        [Display(Name = "Платных мест")]
        public int PaidPlaces { get; set; }

        // Навигационное свойство
        public virtual ICollection<Application>? Applications { get; set; }
    }
}