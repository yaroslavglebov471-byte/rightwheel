using Microsoft.EntityFrameworkCore;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;
using RightWheel.Domain.Models;
namespace RightWheel.Infrastructure.Repositories

{
    public class PartRepository : IPartRepository
    {
        private readonly AppDbContext _db;

        public PartRepository(AppDbContext db) => _db = db;

        public async Task<(List<PartDTO> Items, int Total)> GetAllAvailableAsync(PartsQuery partsQuery)
        {
            var query = _db.Parts
                .AsNoTracking()
                .Where(p => p.Quantity > 0);

            if (!string.IsNullOrWhiteSpace(partsQuery.Name))
            {
                query = query.Where(p => EF.Functions.ILike(p.Name, $"%{partsQuery.Name}%"));
            }

            if (!string.IsNullOrWhiteSpace(partsQuery.Brand) || !string.IsNullOrWhiteSpace(partsQuery.Model))
            {
                query = query.Where(p => p.Cars.Any(c =>
                    (string.IsNullOrWhiteSpace(partsQuery.Brand) || c.Brand == partsQuery.Brand) &&
                    (string.IsNullOrWhiteSpace(partsQuery.Model) || c.Model == partsQuery.Model)));
            }

            if (partsQuery.MinPrice.HasValue)
                query = query.Where(p => p.Price >= partsQuery.MinPrice.Value);

            if (partsQuery.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= partsQuery.MaxPrice.Value);

            if (partsQuery.CategoryIds.Any())
            {
                query = query.Where(p => p.Categories.Any(c => partsQuery.CategoryIds.Contains(c.Id) || (c.ParentCategoryId.HasValue && partsQuery.CategoryIds.Contains(c.ParentCategoryId.Value))));
            }

            var total = await query.CountAsync();

            query = partsQuery.SortType switch
            {
                SortType.SortDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                SortType.SortAsc => query.OrderBy(p => p.Price).ThenBy(p => p.Id),
                _ => query.OrderBy(p => p.Id)
            };

            var items = await query
                .Skip((partsQuery.Page - 1) * partsQuery.PageSize)
                .Take(partsQuery.PageSize)
                .Select(p => new PartDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Description = p.Description,
                    Position = p.Position,
                    Images = p.Images
                        .Select(i => new ImageDTO {Id = i.Id, ObjectKey = i.ObjectKey})
                        .ToList(),
                    Categories = p.Categories
                        .Select(c => new CategoryDTO
                        {
                            Id = c.Id,
                            Name = c.Name,
                            ParentCategoryId = c.ParentCategoryId
                        })
                        .ToList(),
                    Cars = p.Cars
                        .Select(c => new CarDTO
                        {
                            Id = c.Id,
                            Brand = c.Brand,
                            Model = c.Model,
                            Engine = c.Engine,
                        })
                        .ToList()
                })
                .ToListAsync();
            return (items, total);
        }

        public async Task<PartDTO?> GetPartAsync(long id, CancellationToken ct)
        {
            var part = await _db.Parts
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PartDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    Description = p.Description,
                    Position = p.Position,
                    Images = p.Images
                        .Select(i => new ImageDTO { Id = i.Id, ObjectKey = i.ObjectKey })
                        .ToList(),
                    Categories = p.Categories
                        .Select(c => new CategoryDTO
                        {
                            Id = c.Id,
                            Name = c.Name,
                            ParentCategoryId = c.ParentCategoryId
                        })
                        .ToList(),
                    Cars = p.Cars
                        .Select(c => new CarDTO
                        {
                            Id = c.Id,
                            Brand = c.Brand,
                            Engine = c.Engine,
                            Model = c.Model
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync(ct);
            return part;
        }

        public void Add(Part part) => _db.Parts.Add(part);

        public async Task<Part?> GetForUpdateAsync(long id)
        {
            var part = await _db.Parts
                .Include(p => p.Cars)
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);
            return part;
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();

        public async Task<bool> DeleteAsync(long id)
        {
            var affected = await _db.Parts
                .Where(p => p.Id == id)
                .ExecuteDeleteAsync();
            if (affected == 0) return false;
            return true;
        }

        public async Task<List<Category>> GetCategoriesByIdsTracked(List<long> ids)
        {
            var categories = await _db.Categories
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();
            return categories;
        }
        public async Task<List<Car>> GetCarsByIdsTracked(List<long> ids)
        {
            var cars = await _db.Cars
                .Where(c => ids.Contains(c.Id))
                .ToListAsync();
            return cars;
        }
        public async Task<Dictionary<long, PartPriceInfo>> GetPriceInfoByIdsAsync(
            IReadOnlyCollection<long> ids, CancellationToken ct)
        {
            var parts = await _db.Parts
                .Where(p => ids.Contains(p.Id))
                .Select(p => new PartPriceInfo(p.Id, p.Name, p.Price))
                .ToDictionaryAsync(p => p.Id, ct);
            return parts;
        }

        public async Task<int?> ChangeQuantityAsync(long id, int amount, CancellationToken ct)
        {
            var affected = await _db.Parts
                .Where(p => p.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantity, p => p.Quantity + amount < 0 ? 0 : p.Quantity + amount), ct);
            if (affected == 0) return null;
            var newQuantity = await _db.Parts
                .Where(p => p.Id == id)
                .Select(p => p.Quantity)
                .FirstOrDefaultAsync(ct);
            return newQuantity;
        }

    }
}
