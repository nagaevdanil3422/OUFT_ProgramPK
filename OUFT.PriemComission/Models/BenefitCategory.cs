using System.ComponentModel.DataAnnotations;

namespace OUFT.PriemComission.Models
{
    public class BenefitCategory
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int BonusPoints { get; set; } = 0;

        public bool RequiresDocument { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<ApplicationBenefit>? ApplicationBenefits { get; set; }
    }
}