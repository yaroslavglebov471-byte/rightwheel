using RightWheel.Application.DTO.Response;

namespace RightWheel.Application.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllCategoriesAsync();
    }
}
