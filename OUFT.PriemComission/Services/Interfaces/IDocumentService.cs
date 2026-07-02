using OUFT.PriemComission.DTOs;

namespace OUFT.PriemComission.Services
{
    public interface IDocumentService
    {
        Task<DocumentDto> AddDocumentAsync(int applicationId, DocumentCreateDto dto);
        Task<bool> DeleteDocumentAsync(int documentId);
        Task<IEnumerable<DocumentDto>> GetDocumentsByApplicationAsync(int applicationId);
    }
}