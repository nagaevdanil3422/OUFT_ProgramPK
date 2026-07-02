namespace OUFT.PriemComission.DTOs
{
    public class AbiturientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Snils { get; set; }
        public string? RegistrationAddress { get; set; }
        public string? PassportSeries { get; set; }
        public string? PassportNumber { get; set; }
        public string? PassportIssuedBy { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? Note { get; set; }
        public List<ApplicationDto>? Applications { get; set; }
    }

    public class AbiturientCreateDto
    {
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? Patronymic { get; set; }
        public DateTime BirthDate { get; set; }
        public string? PassportSeries { get; set; }
        public string? PassportNumber { get; set; }
        public string? PassportIssuedBy { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? RegistrationAddress { get; set; }
        public string? Snils { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Note { get; set; }
    }

    public class AbiturientListDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int ApplicationsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // ===== ДЛЯ ЭКСПОРТА В EXCEL =====
    public class AbiturientExportDto
    {
        public int RowNumber { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? PassportSeries { get; set; }
        public string? PassportNumber { get; set; }
        public string? PassportIssuedBy { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string? RegistrationAddress { get; set; }
        public string? Snils { get; set; }
        public string? CertificateType { get; set; } // "Оригинал" / "Копия"
        public string? CertificateSeries { get; set; }
        public string? CertificateNumber { get; set; }
        public string? CertificateIssuedBy { get; set; }
        public DateTime? CertificateIssueDate { get; set; }
        public decimal? AverageScore { get; set; }
        public string? Note { get; set; }
        public string? SpecialtyCode { get; set; }
        public string? SpecialtyName { get; set; }
        public string? StudyForm { get; set; }
        public string? Department { get; set; }
    }
}