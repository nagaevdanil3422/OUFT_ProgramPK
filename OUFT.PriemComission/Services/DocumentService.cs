using Microsoft.EntityFrameworkCore;
using OUFT.PriemComission.Data;
using OUFT.PriemComission.DTOs;
using OUFT.PriemComission.Models;

namespace OUFT.PriemComission.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly CollegeDbContext _context;

        public DocumentService(CollegeDbContext context)
        {
            _context = context;
        }

        public async Task<DocumentDto> AddDocumentAsync(int applicationId, DocumentCreateDto dto)
        {
            // 👇 Используем полное имя с пространством имен
            var document = new OUFT.PriemComission.Models.Document
            {
                ApplicationId = applicationId,
                DocType = Enum.Parse<DocumentType>(dto.DocumentType),
                Series = dto.Series,
                Number = dto.Number,
                IssuedBy = dto.IssuedBy,
                IssueDate = dto.IssueDate,
                IsOriginal = dto.IsOriginal
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return new DocumentDto
            {
                Id = document.Id,
                DocumentType = document.DocType.ToString(),
                Series = document.Series,
                Number = document.Number,
                IssuedBy = document.IssuedBy,
                IssueDate = document.IssueDate,
                IsOriginal = document.IsOriginal
            };
        }

        public async Task<bool> DeleteDocumentAsync(int documentId)
        {
            var document = await _context.Documents.FindAsync(documentId);
            if (document == null) return false;

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<DocumentDto>> GetDocumentsByApplicationAsync(int applicationId)
        {
            return await _context.Documents
                .Where(d => d.ApplicationId == applicationId)
                .Select(d => new DocumentDto
                {
                    Id = d.Id,
                    DocumentType = d.DocType.ToString(),
                    Series = d.Series,
                    Number = d.Number,
                    IssuedBy = d.IssuedBy,
                    IssueDate = d.IssueDate,
                    IsOriginal = d.IsOriginal
                })
                .ToListAsync();
        }
    }
}