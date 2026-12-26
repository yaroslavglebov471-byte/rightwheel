using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public interface IImageService
    {
        Task<(long Id, string Url)> UploadImageAsync(long partId, Stream stream, string contentType, long length, CancellationToken ct);
        Task DeleteImageAsync(long imageId, long partId, CancellationToken ct);

    }
}
