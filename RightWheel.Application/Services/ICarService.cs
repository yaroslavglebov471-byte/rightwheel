using RightWheel.Application.DTO.Response;

namespace RightWheel.Application.Services
{
    public interface ICarService
    {
        Task<List<CarDTO>> GetAllCarsConfigurationAsync();
    }
}
