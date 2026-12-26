using Microsoft.EntityFrameworkCore;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;

namespace RightWheel.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        public readonly AppDbContext _db;

        public CategoryRepository(AppDbContext db) => _db = db;

        public async Task<List<CategoryDTO>> GetAllCategoriesAsync()
        {
            var categories = await _db.Categories
                .AsNoTracking()
                .Select(c => new CategoryDTO {
                    Id = c.Id,
                    Name = c.Name,
                    ParentCategoryId = c.ParentCategoryId
                })
                .ToListAsync();
            return categories;
        }
    }
}
