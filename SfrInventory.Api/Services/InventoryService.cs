using Microsoft.EntityFrameworkCore;
using SfrInventory.Api.Data;
using SfrInventory.Api.DTOs;
using SfrInventory.Api.Models;

namespace SfrInventory.Api.Services;

public interface IInventoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<List<ProductDto>> GetProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<bool> UpdateStockAsync(int productId, int quantity);
}

public class InventoryService : IInventoryService
{
    private readonly ApplicationDbContext _context;

    public InventoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryDto 
            { 
                Id = c.Id, 
                Name = c.Name, 
                Description = c.Description,
                ParentCategoryId = c.ParentCategoryId 
            })
            .ToListAsync();
    }

    public async Task<List<ProductDto>> GetProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                SKU = p.SKU,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : "Kateqoriyasız"
            })
            .ToListAsync();
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var p = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (p == null) return null;
        
        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            SKU = p.SKU,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name
        };
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            SKU = dto.SKU,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };
        
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        
        return await GetProductByIdAsync(product.Id) ?? new ProductDto();
    }

    public async Task<bool> UpdateStockAsync(int productId, int quantity)
    {
        var p = await _context.Products.FindAsync(productId);
        if (p == null) return false;
        
        p.StockQuantity += quantity;
        await _context.SaveChangesAsync();
        return true;
    }
}
