using AutoMapper;
using WebApi.Data.Models;
using WebApi.Data.Repositories;
using WebApi.Shared.DTO;
using WebApi.Shared.Exceptions;

namespace WebApi.Logic.Service;

public class ProductService(
    ProductRepository productRepository ,
    CategoryRepository categoryRepository,
    IMapper mapper)
{
    public async Task<ProductDetailDto?> GetByIdAsync(int id)
    {
        var product = await productRepository.GetProductReviewByIdAsync(id)
             ?? throw new NotFoundException($"Product NotFound with id: {id}");
        var productDto = mapper.Map<ProductDetailDto>(product);
        return productDto;
    }

    public async Task<ProductReadDto> CreateAsync(ProductCreateDto productCreateDto)
    {
        var category = await categoryRepository.GetByIdAsync(productCreateDto.CategoryId)
            ?? throw new BadRequestException($"Category NotFoudn with id {productCreateDto.CategoryId}");
       
        var product = mapper.Map<Product>(productCreateDto);
        await productRepository.CreateAsync(product);
        var productReadDto = mapper.Map<ProductReadDto>(product);
        return productReadDto;
    }

    public async Task<ProductReadDto> UpdateAsync(int id, ProductUpdateDto productDto)
    {
        var category = await categoryRepository.GetByIdAsync(productDto.CategoryId)
           ?? throw new BadRequestException($"Category NotFound with id {productDto.CategoryId}");
        var existingProduct = await productRepository.GetByIdAsync(id)
             ?? throw new NotFoundException($"Product NotFound with id: {id}");
        mapper.Map(productDto, existingProduct);
        await productRepository.UpdateAsync(existingProduct);
        var product = mapper.Map<ProductReadDto>(existingProduct);
        return product;
    }

    public async Task DeleteAsync(int id)
    {
        var product = await productRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Product NotFound with id: {id}");
        await productRepository.DeleteAsync(product);
    }

    public async Task<List<ProductReadDto>> FilterProductsAsync(ProductFilterDto filter)
    {
        var products = await productRepository.FilterProductsAsync(filter);
        var result = mapper.Map<List<ProductReadDto>>(products);
        return result;
    }



}
