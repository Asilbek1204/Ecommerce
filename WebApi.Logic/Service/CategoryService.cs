
using AutoMapper;
using System.Threading.Tasks;
using WebApi.Data.Models;
using WebApi.Data.Repositories;
using WebApi.Logic.Interfaces;
using WebApi.Shared.DTO;
using WebApi.Shared.Exceptions;

namespace WebApi.Logic.Service;

public class CategoryService(CategoryRepository categoryRepository, IMapper mapper ) : ICategoryService
{
    public async Task<List<CategoryReadDto>> GetAllAsync()
   {
       var categories = await categoryRepository.GetAllAsync();
       var categoryDtos = mapper.Map<List<CategoryReadDto>>(categories);
       return categoryDtos;
    }

    public async Task<CategoryReadDto?> GetByIdAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id) 
          ?? throw new NotFoundException($"Category NotFound with id: {id}");  ;
        var categoryDto = mapper.Map<CategoryReadDto>(category);
        return categoryDto;
    }

    public async Task<CategoryReadDto> CreateAsync(CategoryCreateDto categoryCreateDto)
    {
        var category = mapper.Map<Category>(categoryCreateDto);
        await categoryRepository.CreateAsync(category); 
        return mapper.Map<CategoryReadDto>(category);
    }
    public async Task<CategoryReadDto> UpdateAsync(int id, CategoryCreateDto categoryDto)
    {
        var existingCategory = await categoryRepository.GetByIdAsync(id) 
            ?? throw new NotFoundException($"Category NotFound with id: {id}"); ;
        mapper.Map(categoryDto, existingCategory);
        await categoryRepository.UpdateAsync(existingCategory);
        var category = mapper.Map<CategoryReadDto>(existingCategory);
        return category;
    }

    public async Task DeleteAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Category NotFound with id: {id}"); ;
        await categoryRepository.DeleteAsync(category);
    }

}
