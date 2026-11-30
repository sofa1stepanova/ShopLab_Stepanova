using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using ShopLab.Models;
using ShopLab.Repositories;
namespace ShopLab.Services;

// Правила проверяются и здесь, чтобы они работали вне веб-формы.
public class ProductService(IProductRepository repository) {
    public Task<List<Product>> SearchAsync(ProductFilter filter) {
        Validator.ValidateObject(filter, new ValidationContext(filter), true);
        return repository.SearchAsync(filter);
    }
    public Task<List<CategorySummary>> GetStatisticsAsync() => repository.GetStatisticsAsync();
    public Task<Product?> GetAsync(string id) { ValidateId(id); return repository.GetByIdAsync(id); }
    public Task<string?> GetJsonAsync(string id) { ValidateId(id); return repository.GetDocumentJsonAsync(id); }
    public Task AddAsync(Product product) {
        Validate(product);
        product.Id = null; // Идентификатор создаётся при вставке.
        return repository.AddAsync(product);
    }
    public Task<List<Product>> GetManyAsync(IEnumerable<string> ids) {
        var list = (ids ?? [])
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .Select(i => i.Trim())
            .Distinct()
            .ToList();

        if (list.Count == 0)
            throw new ValidationException("Передайте хотя бы один id.");

        foreach (var id in list)
            ValidateId(id);           // уже есть в классе, бросает ValidationException

        return repository.GetByIdsAsync(list);
    }
    public Task<bool> UpdateAsync(Product product) { ValidateId(product.Id); Validate(product); return repository.UpdateAsync(product); }
    public Task<bool> DeleteAsync(string id) { ValidateId(id); return repository.DeleteAsync(id); }
    private static void ValidateId(string? id) {
        if (!ObjectId.TryParse(id, out _)) throw new ValidationException("Неверный идентификатор товара.");
    }
    private static void Validate(Product product) {
        product.Name = (product.Name ?? "").Trim();
        product.Category = (product.Category ?? "").Trim();
        product.Details ??= new();
        product.Details.Color = (product.Details.Color ?? "").Trim();
        product.Details.Material = (product.Details.Material ?? "").Trim();
        product.Tags = (product.Tags ?? []).Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).Distinct().ToList();
        Validator.ValidateObject(product, new ValidationContext(product), true);
        Validator.ValidateObject(product.Details, new ValidationContext(product.Details), true);
    }
}
