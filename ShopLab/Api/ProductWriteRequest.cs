using System.ComponentModel.DataAnnotations;
using ShopLab.Models;
namespace ShopLab.Api;

/// <summary>Данные создания и изменения товара. Идентификатор задаётся сервером или URL.</summary>
public class ProductWriteRequest {
    /// <summary>Название товара, до 100 символов.</summary>
    [Required, StringLength(100)] public string Name { get; set; } = "";
    /// <summary>Категория товара, до 60 символов.</summary>
    [Required, StringLength(60)] public string Category { get; set; } = "";
    /// <summary>Цена от 0 до 10 000 000. Десятичный разделитель в JSON — точка.</summary>
    [Range(typeof(decimal), "0", "10000000")] public decimal Price { get; set; }
    /// <summary>Остаток на складе от 0 до 1 000 000.</summary>
    [Range(0, 1000000)] public int Stock { get; set; }
    /// <summary>Метки товара. Сервис удаляет пустые строки, пробелы по краям и дубликаты.</summary>
    [Required] public List<string> Tags { get; set; } = [];
    /// <summary>Вложенные характеристики товара.</summary>
    [Required] public ProductDetails Details { get; set; } = new();
    public Product ToProduct(string? id = null) => new() {
        Id = id, Name = Name, Category = Category, Price = Price,
        Stock = Stock, Tags = Tags, Details = Details
    };
}
