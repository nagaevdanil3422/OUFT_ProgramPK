using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OUFT.PriemComission.Models
{
    public class ApplicationBenefit
    {
        public int Id { get; set; }

        public int ApplicationId { get; set; }
        [ForeignKey("ApplicationId")]
        public virtual Application? Application { get; set; }

        public int BenefitCategoryId { get; set; }
        [ForeignKey("BenefitCategoryId")]
        public virtual BenefitCategory? BenefitCategory { get; set; }

        public BenefitStatus Status { get; set; } = BenefitStatus.Pending;

        public string? DocumentNumber { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? DocumentIssuedBy { get; set; }
        public string? Note { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }
    }

    public enum BenefitStatus
    {
        Pending,
        Verified,
        Rejected,
        NeedsClarification
    }
}