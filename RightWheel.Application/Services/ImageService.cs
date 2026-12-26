using Microsoft.Extensions.Logging;
using RightWheel.Application.Common.Storage;
using RightWheel.Application.Repositories;
using RightWheel.Application.Сommon.Exceptions;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public class ImageService : IImageService
    {
        private readonly IImageRepository _imageRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IPartRepository _partRepository;
        private ILogger<ImageService> _logger;
        private static readonly Dictionary<string, string> AllowedTypes = new()
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5мб


        public ImageService(IImageRepository imageRepository, IFileStorage fileStorage,
            IPartRepository partRepository, ILogger<ImageService> logger) {
            _imageRepository = imageRepository;
            _fileStorage = fileStorage;
            _partRepository = partRepository;
            _logger = logger;
        }

        public async Task<(long Id, string Url)> UploadImageAsync(long partId, Stream stream, string contentType, long length, CancellationToken ct)
        {
            if (!AllowedTypes.TryGetValue(contentType, out var extension)) throw ValidationException.WrongContentType();
            if (length == 0 || length > MaxFileSize) throw ValidationException.WrongFileSize();
            var part = await _partRepository.GetPartAsync(partId, ct);
            if (part == null) throw NotFoundException.Part(partId);

            var key = $"parts/{partId}/{Guid.NewGuid()}{extension}";
            await _fileStorage.UploadAsync(key, stream, contentType, ct);

            var image = new PartImage
            {
                PartId = partId,
                ObjectKey = key
            };
            try
            {
                await _imageRepository.AddImageAsync(image, ct);
            }
            catch
            {
                await _fileStorage.DeleteAsync(key, CancellationToken.None);
                throw;
            }
            return (image.Id, _fileStorage.GetUrl(key)); 
        }

        public async Task DeleteImageAsync(long imageId, long partId, CancellationToken ct)
        {
            var part = await _partRepository.GetPartAsync(partId, ct);
            if (part == null) throw NotFoundException.Part(partId);

            var image = await _imageRepository.GetImageAsync(imageId, ct);
            if (image == null || image.PartId != partId) throw NotFoundException.Image(imageId);

            await _imageRepository.DeleteImageAsync(image, ct);

            try
            {
                await _fileStorage.DeleteAsync(image.ObjectKey, CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Не удалось удалить файл {Key}", image.ObjectKey);
            }
        }
    }
}
