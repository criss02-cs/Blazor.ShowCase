using ShowCase.Shared.Models;
using ShowCase.Shared.Services;

namespace ShowCase.InteractiveServer.Services;

public class ProductService : IProductService
{
    private static readonly List<Product> Products =
    [
        new() { Id = 1, Name = "Laptop Pro 15\"", Price = 1299.99m, Category = "Computer" },
        new() { Id = 2, Name = "Mouse Wireless", Price = 49.90m, Category = "Accessori" },
        new() { Id = 3, Name = "Tastiera Meccanica", Price = 129.00m, Category = "Accessori" },
        new() { Id = 4, Name = "Monitor 4K 27\"", Price = 449.00m, Category = "Monitor" },
        new() { Id = 5, Name = "Telefono Android", Price = 699.00m, Category = "Smartphone" },
        new() { Id = 6, Name = "iPhone 15", Price = 999.00m, Category = "Smartphone" },
        new() { Id = 7, Name = "Tablet 10\"", Price = 349.00m, Category = "Tablet" },
        new() { Id = 8, Name = "Cuffie Bluetooth", Price = 89.00m, Category = "Audio" },
        new() { Id = 9, Name = "Webcam HD", Price = 79.90m, Category = "Accessori" },
        new() { Id = 10, Name = "SSD 1TB", Price = 109.00m, Category = "Storage" },
    ];

    public Task<IEnumerable<Product>> GetProductsAsync(string? category = null)
    {
        var result = string.IsNullOrEmpty(category)
            ? Products.AsEnumerable()
            : Products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(result);
    }

    public Task<IEnumerable<string>> GetCategoriesAsync() =>
        Task.FromResult(Products.Select(p => p.Category).Distinct());
}
