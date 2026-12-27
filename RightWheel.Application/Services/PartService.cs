using RightWheel.Application.Common.Storage;
using RightWheel.Application.DTO.Request;
using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;
using RightWheel.Application.Сommon.Exceptions;
using RightWheel.Domain.Models;

namespace RightWheel.Application.Services
{
    public class PartService : IPartService
    {
        private readonly IPartRepository _partRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IFileStorage _fileStorage;

        public PartService(IPartRepository partRepository, IOrderRepository orderRepository, IFileStorage fileStorage)
        {
            _partRepository = partRepository;
            _orderRepository = orderRepository;
            _fileStorage = fileStorage;
        }
        public async Task<(List<PartDTO> Items, int Total)> GetAllPartsAsync(PartsQuery partsQuery)
        {
            var (items, total) = await _partRepository.GetAllAvailableAsync(partsQuery);
            foreach (var image in items.SelectMany(p => p.Images))
                image.Url = _fileStorage.GetUrl(image.ObjectKey);
            return (items, total);
        }

        public async Task<PartDTO> GetPartByIdAsync(long id, CancellationToken ct)
        {
            var part = await _partRepository.GetPartAsync(id, ct);
            if (part is null) throw NotFoundException.Part(id);
            foreach (var image in part.Images)
                image.Url = _fileStorage.GetUrl(image.ObjectKey);
            return part;
        }

        public async Task EditByIdAsync(long id, PartRequest request)
        {
            var part = await _partRepository.GetForUpdateAsync(id);
            if (part == null) throw NotFoundException.Part(id);
            var categoryIds = request.CategoryIds.Distinct().ToList();
            var categories = await _partRepository.GetCategoriesByIdsTracked(categoryIds);
            var carsIds = request.CarIds.Distinct().ToList();
            var cars = await _partRepository.GetCarsByIdsTracked(carsIds);
            if (categories.Count != categoryIds.Count) throw ValidationException.NonexistentСategoryIds();
            if (cars.Count != carsIds.Count) throw ValidationException.NonexistentCarsIds();

            part.Price = request.Price;
            part.Name = request.Name;
            part.Description = request.Description;
            part.Position = request.Position ?? part.Position;
            part.Categories = !categories.Any() == true ? part.Categories : categories;
            part.Cars = !cars.Any() == true ? part.Cars : cars;

            await _partRepository.SaveChangesAsync();
        }

        public async Task<long> CreatePartAsync(PartRequest request)
        {
            var categoryIds = request.CategoryIds.Distinct().ToList();
            var categories = await _partRepository.GetCategoriesByIdsTracked(categoryIds);
            var carsIds = request.CarIds.Distinct().ToList();
            var cars = await _partRepository.GetCarsByIdsTracked(carsIds);
            if (categories.Count != categoryIds.Count) throw ValidationException.NonexistentСategoryIds();
            if (cars.Count != carsIds.Count) throw ValidationException.NonexistentCarsIds(); 
            var part = new Part
            {
                Price = request.Price,
                Name = request.Name,
                Description = request.Description,
                Position = request.Position,
                Cars = cars,
                Categories = categories,
            };

            _partRepository.Add(part);
            await _partRepository.SaveChangesAsync();
            return part.Id;
        }

        public async Task DeleteByIdAsync(long id)
        {
            var existsOrder = await _orderRepository.ExistsByPartIdAsync(id);
            if (existsOrder) throw ConflictException.ExistsOrderWithPart(id);
            await _partRepository.DeleteAsync(id);
        }

        public async Task<int> ChangeQuantityAsync(long id, int amount, CancellationToken ct)
        {
            var newQuantity = await _partRepository.ChangeQuantityAsync(id, amount, ct);
            if (newQuantity == null) throw NotFoundException.Part(id);
            return newQuantity.Value;
        }
    }
}
