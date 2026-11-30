using ShopLab.Models;
namespace ShopLab.Repositories;
public interface IProductRepository {
    Task<List<Product>> SearchAsync(ProductFilter filter);
    Task<Product?> GetByIdAsync(string id);
    Task AddAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(string id);
    Task<List<CategorySummary>> GetStatisticsAsync();
    Task<string?> GetDocumentJsonAsync(string id);
    Task<List<Product>> GetByIdsAsync(IEnumerable<string> ids);
}
