namespace OUFT.PriemComission.DTOs
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public string? Series { get; set; }
        public string? Number { get; set; }
        public string? IssuedBy { get; set; }
        public DateTime? IssueDate { get; set; }
        public bool IsOriginal { get; set; }
    }

    public class DocumentCreateDto
    {
        public string DocumentType { get; set; } = string.Empty;
        public string? Series { get; set; }
        public string? Number { get; set; }
        public string? IssuedBy { get; set; }
        public DateTime? IssueDate { get; set; }
        public bool IsOriginal { get; set; }
    }
}