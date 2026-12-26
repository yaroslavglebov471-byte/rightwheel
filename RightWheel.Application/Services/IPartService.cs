using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;

namespace RightWheel.Application.Services
{
    public interface IPartService
    {
        Task<(List<PartDTO> Items, int Total)> GetAllPartsAsync(PartsQuery query);
        Task<PartDTO> GetPartByIdAsync(long id, CancellationToken ct);
        Task<long> CreatePartAsync(PartRequest request);
        Task EditByIdAsync(long id, PartRequest request);
        Task DeleteByIdAsync(long id);
        Task<int> ChangeQuantityAsync(long id, int amount, CancellationToken ct);
    }
}
