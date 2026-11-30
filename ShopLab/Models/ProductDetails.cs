using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;
namespace ShopLab.Models;
    /// <summary>Характеристики товара, вложенный документ details.</summary>
[BsonIgnoreExtraElements]
public class ProductDetails {
    /// <summary>Цвет, до 50 символов.</summary>
    [StringLength(50)] public string Color { get; set; } = "";
    /// <summary>Материал, до 50 символов.</summary>
    [StringLength(50)] public string Material { get; set; } = "";
}
