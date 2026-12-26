using RightWheel.Domain.Models;

namespace RightWheel.Application.Repositories
{
    public interface IImageRepository
    {
        Task AddImageAsync(PartImage image, CancellationToken ct);
        Task<PartImage?> GetImageAsync(long imageId, CancellationToken ct);
        Task DeleteImageAsync(PartImage image, CancellationToken ct);
    }
}
