using RightWheel.Application.DTO.Response;

namespace RightWheel.Application.Repositories
{
    public interface ICarRepository
    {
        Task<List<CarDTO>> GetAllCarsConfigurationAsync();
    }
}
