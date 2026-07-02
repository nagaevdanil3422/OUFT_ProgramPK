namespace OUFT.PriemComission.DTOs
{
    public class ApplicationDto
    {
        public int Id { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string SpecialtyName { get; set; } = string.Empty;
        public string StudyForm { get; set; } = string.Empty;
        public decimal? AverageScore { get; set; }
        public decimal? TotalRatingScore { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<DocumentDto>? Documents { get; set; }
        public string? AbiturientFullName { get; set; }
        public bool HasOriginalCertificate { get; set; }

        // Поля для аттестата
        public string? CertificateSeries { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CertificateIssuedBy { get; set; }
        public DateTime? CertificateIssueDate { get; set; }

        // ===== ЛЬГОТЫ =====
        public List<ApplicationBenefitDto>? Benefits { get; set; }
    }

    public class ApplicationCreateDto
    {
        public int AbiturientId { get; set; }
        public int SpecialtyId { get; set; }
        public decimal? AverageScore { get; set; }
        public int? EgeTotalScore { get; set; }
        public int IndividualAchievements { get; set; }
        public bool HasOriginalCertificate { get; set; }
        public string? CertificateSeries { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CertificateIssuedBy { get; set; }
        public DateTime? CertificateIssueDate { get; set; }
    }

    public class RatingResultDto
    {
        public int Place { get; set; }
        public string FullName { get; set; } = string.Empty;
        public decimal TotalScore { get; set; }
        public bool IsOriginal { get; set; }
        public bool IsRecommended { get; set; }
    }
}