using WebApi.Shared.DTO;

namespace WebApi.Logic.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryReadDto>> GetAllAsync();
        Task<CategoryReadDto?> GetByIdAsync(int id);
        Task<CategoryReadDto?> CreateAsync(CategoryCreateDto dto);
        Task<CategoryReadDto?> UpdateAsync(int id, CategoryCreateDto dto);
        Task DeleteAsync(int id);
    }
}
