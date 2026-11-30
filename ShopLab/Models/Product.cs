using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace ShopLab.Models;

    /// <summary>Товар каталога. MongoDB хранит цену как Decimal128, API возвращает JSON number.</summary>
[BsonIgnoreExtraElements]
public class Product {
    /// <summary>Идентификатор MongoDB ObjectId: 24 шестнадцатеричных символа.</summary>
    [BsonId, BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    /// <summary>Название товара, обязательно, до 100 символов.</summary>
    [Required(ErrorMessage = "Укажите название"), StringLength(100)]
    public string Name { get; set; } = "";
    /// <summary>Категория, обязательно, до 60 символов.</summary>
    [Required(ErrorMessage = "Укажите категорию"), StringLength(60)]
    public string Category { get; set; } = "";
    /// <summary>Цена от 0 до 10 000 000.</summary>
    [Range(typeof(decimal), "0", "10000000", ErrorMessage = "Цена: от 0 до 10 000 000"), BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }
    /// <summary>Остаток от 0 до 1 000 000.</summary>
    [Range(0, 1000000, ErrorMessage = "Остаток: от 0 до 1 000 000")]
    public int Stock { get; set; }
    /// <summary>Метки товара.</summary>
    public List<string> Tags { get; set; } = [];
    /// <summary>Вложенные характеристики.</summary>
    public ProductDetails Details { get; set; } = new();
}
