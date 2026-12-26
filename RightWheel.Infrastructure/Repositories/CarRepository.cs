using RightWheel.Application.DTO.Response;
using Microsoft.EntityFrameworkCore;
using RightWheel.Application.Repositories;

namespace RightWheel.Infrastructure.Repositories
{
    public class CarRepository : ICarRepository
    {
        private AppDbContext _db;

        public CarRepository(AppDbContext db) => _db = db;
        public async Task<List<CarDTO>> GetAllCarsConfigurationAsync()
        {
            var cars = await _db.Cars
                .AsNoTracking()
                .OrderBy(c => c.Brand)
                .ThenBy(c => c.Model)
                .Select(c => new CarDTO { 
                    Id = c.Id, 
                    Brand = c.Brand, 
                    Model = c.Model,
                    Engine = c.Engine
                })
                .ToListAsync();
            return cars;
        }
    }
}
