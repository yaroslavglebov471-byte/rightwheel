using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Repositories
{
    public interface IPartRepository
    {
        Task<(List<PartDTO> Items, int Total)> GetAllAvailableAsync(PartsQuery query);
        Task<PartDTO?> GetPartAsync(long id, CancellationToken ct);
        void Add(Part part);
        Task<Part?> GetForUpdateAsync(long id);
        Task SaveChangesAsync();
        Task<bool> DeleteAsync(long id);
        Task<List<Category>> GetCategoriesByIdsTracked(List<long> ids);
        Task<List<Car>> GetCarsByIdsTracked(List<long> ids);
        Task<Dictionary<long, PartPriceInfo>> GetPriceInfoByIdsAsync(
            IReadOnlyCollection<long> ids, CancellationToken ct);
        Task<int?> ChangeQuantityAsync(long id, int amount, CancellationToken ct);
    }
}
