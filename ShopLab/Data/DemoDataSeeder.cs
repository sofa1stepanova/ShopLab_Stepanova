using MongoDB.Driver;
using ShopLab.Models;
namespace ShopLab.Data;
public class DemoDataSeeder(IMongoDatabase database) {
    private IMongoCollection<Product> Products => database.GetCollection<Product>("products");
    public async Task<string> SeedIfEmptyAsync() {
        EnsureTeachingDatabase();
        if (await Products.CountDocumentsAsync(Builders<Product>.Filter.Empty) != 0)
            return "В коллекции уже есть товары: загрузка пропущена, изменения сохранены.";
        await Products.InsertManyAsync(CreateProducts());
        return "Добавлено 18 учебных товаров. Обновите коллекцию products в Compass.";
    }
    public async Task ResetAsync() {
        EnsureTeachingDatabase();
        await Products.DeleteManyAsync(Builders<Product>.Filter.Empty);
        await Products.InsertManyAsync(CreateProducts());
    }
    private void EnsureTeachingDatabase() {
        if (database.DatabaseNamespace.DatabaseName is not ("shop_lab_teacher" or "shop_lab_student"))
            throw new InvalidOperationException("Загрузка/сброс разрешены только для shop_lab_teacher и shop_lab_student.");
    }
    public static List<Product> CreateProducts() {
        string[] names = ["Клавиатура", "Мышь", "Монитор", "Наушники", "Камера", "Колонка", "Футболка", "Куртка", "Кепка", "Шарф", "Перчатки", "Рубашка", "Блокнот", "Ручка", "Рюкзак", "Папка", "Пенал", "Карандаш"];
        decimal[] prices = [3500,1500,22000,4500,6200,3100,1200,8500,900,1800,1400,3200,450,120,2800,250,600,80];
        var result = new List<Product>();
        for (var i = 0; i < names.Length; i++) result.Add(new Product {
            Id = (i + 1).ToString("x24"), Name = names[i],
            Category = i < 6 ? "electronics" : i < 12 ? "clothes" : "stationery",
            Price = prices[i], Stock = i % 5 == 0 ? 0 : i + 2,
            Tags = i % 2 == 0 ? ["sale", "popular"] : ["new"],
            Details = new() { Color = i % 2 == 0 ? "black" : "white", Material = i < 6 ? "plastic" : i < 12 ? "cotton" : "mixed" }
        });
        return result;
    }
}
