using OUFT.PriemComission.DTOs;

namespace OUFT.PriemComission.Services
{
    public interface IAbiturientService
    {
        Task<IEnumerable<AbiturientListDto>> GetAllAbiturientsAsync();
        Task<AbiturientDto?> GetAbiturientByIdAsync(int id);
        Task<AbiturientDto> CreateAbiturientAsync(AbiturientCreateDto dto);
        Task<AbiturientDto?> UpdateAbiturientAsync(int id, AbiturientCreateDto dto);
        Task<bool> DeleteAbiturientAsync(int id);
        Task<IEnumerable<AbiturientListDto>> SearchAbiturientsAsync(string searchTerm);
        Task<bool> ClearAllDataAsync(); 
    }
}