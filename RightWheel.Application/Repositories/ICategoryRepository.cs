using RightWheel.Application.DTO.Response;

namespace RightWheel.Application.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDTO>> GetAllCategoriesAsync();
    }
}
