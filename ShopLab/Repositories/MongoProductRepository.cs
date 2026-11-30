using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using ShopLab.Models;
namespace ShopLab.Repositories;

// Единственное место, где прикладные операции обращаются к MongoDB.
public class MongoProductRepository(IMongoDatabase database) : IProductRepository {
    private readonly IMongoCollection<Product> _products = database.GetCollection<Product>("products");

    public Task<List<Product>> SearchAsync(ProductFilter filter) {
        var f = Builders<Product>.Filter;
        var query = f.Empty;
        if (!string.IsNullOrWhiteSpace(filter.Category)) query &= f.Eq(p => p.Category, filter.Category.Trim());
        if (filter.MaxPrice.HasValue) query &= f.Lte(p => p.Price, filter.MaxPrice.Value);
        if (filter.InStockOnly) query &= f.Gt(p => p.Stock, 0);
        if (!string.IsNullOrWhiteSpace(filter.Tag)) query &= f.AnyEq(p => p.Tags, filter.Tag.Trim());
        if (!string.IsNullOrWhiteSpace(filter.Color)) query &= f.Eq(p => p.Details.Color, filter.Color.Trim());
        // Фильтрация и сортировка выполняются сервером БД, до ToListAsync.
        return _products.Find(query).SortBy(p => p.Name).ToListAsync();
    }
    public Task<Product?> GetByIdAsync(string id) => _products.Find(p => p.Id == id).FirstOrDefaultAsync()!;
    public Task AddAsync(Product product) => _products.InsertOneAsync(product);
    public async Task<bool> UpdateAsync(Product product) {
        // $set сохраняет незнакомые приложению поля документа.
        var changes = Builders<Product>.Update
            .Set(p => p.Name, product.Name).Set(p => p.Category, product.Category)
            .Set(p => p.Price, product.Price).Set(p => p.Stock, product.Stock)
            .Set(p => p.Tags, product.Tags).Set(p => p.Details.Color, product.Details.Color)
            .Set(p => p.Details.Material, product.Details.Material);
        var result = await _products.UpdateOneAsync(p => p.Id == product.Id, changes);
        return result.MatchedCount == 1;
    }
    public async Task<bool> DeleteAsync(string id) {
        var result = await _products.DeleteOneAsync(p => p.Id == id);
        return result.DeletedCount == 1;
    }
    public Task<List<CategorySummary>> GetStatisticsAsync() => _products.Aggregate()
        .Group(p => p.Category, group => new CategorySummary {
            Category = group.Key, Count = group.Count(), AveragePrice = group.Average(p => p.Price)
        }).SortBy(x => x.Category).ToListAsync();
    public async Task<string?> GetDocumentJsonAsync(string id) {
        // Читаем настоящий BSON из БД, включая поля, которых нет в классе Product.
        var document = await database.GetCollection<BsonDocument>("products")
            .Find(new BsonDocument("_id", ObjectId.Parse(id))).FirstOrDefaultAsync();
        return document?.ToJson(new JsonWriterSettings { Indent = true, OutputMode = JsonOutputMode.RelaxedExtendedJson });
    }
    public Task<List<Product>> GetByIdsAsync(IEnumerable<string> ids) =>
        _products.Find(Builders<Product>.Filter.In(p => p.Id, ids))
            .SortBy(p => p.Name)
            .ToListAsync();
}
