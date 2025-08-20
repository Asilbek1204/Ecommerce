
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Logic.Service;
using WebApi.Shared.DTO;


namespace ECommerceApi1.Controllers;
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ProductsController(ProductService productService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<ProductReadDto>>> FilterProducts([FromQuery] ProductFilterDto filter)
    {
        var result = await productService.FilterProductsAsync(filter);

        return Ok(result);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await productService.GetByIdAsync(id);
        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto productCreateDto)
    {
        var createdProduct = await productService.CreateAsync(productCreateDto);
        return Ok(createdProduct);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct([FromBody] ProductUpdateDto productDto, [FromRoute] int id )
    {
        var updatedProduct = await productService.UpdateAsync(id, productDto);
        return Ok(updatedProduct);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await productService.GetByIdAsync(id);
        await productService.DeleteAsync(id);
        return NoContent();
    }

}
