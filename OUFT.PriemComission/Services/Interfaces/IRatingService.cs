using OUFT.PriemComission.DTOs;

namespace OUFT.PriemComission.Services
{
    public interface IRatingService
    {
        Task<IEnumerable<RatingResultDto>> CalculateRatingAsync(int specialtyId);
        Task<OrderResult> GenerateEnrollmentOrderAsync(int specialtyId);
    }
}