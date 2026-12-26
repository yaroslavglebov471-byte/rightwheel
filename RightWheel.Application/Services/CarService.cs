using RightWheel.Application.DTO.Response;
using RightWheel.Application.Repositories;

namespace RightWheel.Application.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _carRepository;

        public CarService(ICarRepository carRepository) => _carRepository = carRepository;

        public async Task<List<CarDTO>> GetAllCarsConfigurationAsync()
        {
            var cars = await _carRepository.GetAllCarsConfigurationAsync();
            return cars;
        }

    }
}
