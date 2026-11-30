using System.ComponentModel.DataAnnotations;
namespace ShopLab.Models;
    /// <summary>Фильтры каталога, объединяемые через И.</summary>
public class ProductFilter {
    /// <summary>Точное имя категории с учётом регистра.</summary>
    public string? Category { get; set; }
    /// <summary>Верхняя включительная граница цены, от 0 до 10 000 000.</summary>
    [Range(typeof(decimal), "0", "10000000")] public decimal? MaxPrice { get; set; }
    /// <summary>Только товары с остатком больше нуля.</summary>
    public bool InStockOnly { get; set; }
    /// <summary>Метка в массиве tags, точное совпадение.</summary>
    public string? Tag { get; set; }
    /// <summary>Цвет во вложенном details, точное совпадение.</summary>
    public string? Color { get; set; }
    /// <summary>Служебный признак наличия фильтров; не является параметром API.</summary>
    [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
    public bool IsActive => !string.IsNullOrWhiteSpace(Category) || MaxPrice.HasValue || InStockOnly || !string.IsNullOrWhiteSpace(Tag) || !string.IsNullOrWhiteSpace(Color);
}
    /// <summary>Статистика категории.</summary>
public class CategorySummary {
    /// <summary>Имя категории.</summary>
    public string Category { get; set; } = "";
    /// <summary>Количество товаров (документов), а не сумма остатков.</summary>
    public int Count { get; set; }
    /// <summary>Средняя цена товаров категории.</summary>
    public decimal AveragePrice { get; set; }
}
