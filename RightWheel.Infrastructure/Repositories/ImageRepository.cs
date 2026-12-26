using Microsoft.EntityFrameworkCore;
using RightWheel.Application.Repositories;
using RightWheel.Domain.Models;

namespace RightWheel.Infrastructure.Repositories
{
    public class ImageRepository : IImageRepository
    {
        private readonly AppDbContext _db;

        public ImageRepository(AppDbContext db) => _db = db;

        public async Task AddImageAsync(PartImage image, CancellationToken ct)
        {
            await _db.AddAsync(image, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<PartImage?> GetImageAsync(long imageId, CancellationToken ct)
        {
            var image = await _db.Images.FirstOrDefaultAsync(i => i.Id == imageId, ct);
            return image;
        }
        public async Task DeleteImageAsync(PartImage image, CancellationToken ct)
        {
            _db.Remove(image);
            await _db.SaveChangesAsync(ct);
        }
    }
}
