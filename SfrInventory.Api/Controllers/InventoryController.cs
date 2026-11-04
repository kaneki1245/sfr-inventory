using Microsoft.AspNetCore.Mvc;
using SfrInventory.Api.DTOs;
using SfrInventory.Api.Services;

namespace SfrInventory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        return await _service.GetCategoriesAsync();
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {
        return await _service.GetProductsAsync();
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto dto)
    {
        var result = await _service.CreateProductAsync(dto);
        return CreatedAtAction(nameof(GetProducts), new { id = result.Id }, result);
    }

    [HttpPut("products/{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] int delta)
    {
        var success = await _service.UpdateStockAsync(id, delta);
        if (!success) return NotFound();
        return NoContent();
    }
}
