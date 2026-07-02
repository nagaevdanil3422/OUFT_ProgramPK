namespace OUFT.PriemComission.DTOs
{
    public class BenefitCategoryDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int BonusPoints { get; set; }
        public bool RequiresDocument { get; set; }
        public bool IsActive { get; set; }
    }

    public class BenefitCategoryCreateDto
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int BonusPoints { get; set; } = 0;
        public bool RequiresDocument { get; set; } = true;
    }

    public class ApplicationBenefitDto
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public int BenefitCategoryId { get; set; }
        public string? BenefitCategoryName { get; set; }
        public int BonusPoints { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? DocumentNumber { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? DocumentIssuedBy { get; set; }
        public string? Note { get; set; }
        public DateTime? VerifiedDate { get; set; }
        public string? VerifiedBy { get; set; }
    }

    public class ApplicationBenefitCreateDto
    {
        public int ApplicationId { get; set; }
        public int BenefitCategoryId { get; set; }
        public string? DocumentNumber { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? DocumentIssuedBy { get; set; }
        public string? Note { get; set; }
    }
}