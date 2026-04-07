using ShowCase.Shared.Models;

namespace ShowCase.Shared.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetProductsAsync(string? category = null);
    Task<IEnumerable<string>> GetCategoriesAsync();
}
