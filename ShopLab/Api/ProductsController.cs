using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using ShopLab.Models;
using ShopLab.Services;
namespace ShopLab.Api;

/// <summary>Каталог товаров. Использует тот же ProductService и MongoDB, что и Razor Pages.</summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), 400)]
[ProducesResponseType(typeof(ProblemDetails), 501)]
[ProducesResponseType(typeof(ProblemDetails), 503)]
[ProducesResponseType(typeof(ProblemDetails), 500)]
public class ProductsController(ProductService service) : ControllerBase {
    /// <summary>Получить каталог с фильтрами.</summary>
    /// <remarks>Все фильтры объединяются через И; строки сравниваются точно, с учётом регистра. Без фильтров возвращается весь каталог, отсортированный по названию. Пагинации нет.</remarks>
    /// <param name="filter">Необязательные фильтры каталога.</param>
    /// <response code="200">Массив товаров; если совпадений нет — пустой массив.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Product>), 200)]
    public async Task<ActionResult<List<Product>>> Search([FromQuery] ProductFilter filter) => Ok(await service.SearchAsync(filter));

    /// <summary>Получить товар по идентификатору MongoDB.</summary>
    /// <param name="id">24 шестнадцатеричных символа, например 507f1f77bcf86cd799439011.</param>
    /// <response code="200">Товар.</response>
    /// <response code="404">Товар не найден.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Product), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<Product>> Get(string id) {
        var product = await service.GetAsync(id);
        return product is null ? Problem(statusCode: 404, title: "Товар не найден") : Ok(product);
    }
    
        /// <summary>Получить несколько товаров по списку идентификаторов.</summary>
    /// <param name="ids">Id через запятую или пробел, например 507f...011,507f...012</param>
    /// <response code="200">Массив найденных товаров (сортировка по name). Отсутствующие id не попадают в ответ.</response>
    /// <response code="400">Хотя бы один id не является ObjectId.</response>
    [HttpGet("batch")]
    [ProducesResponseType(typeof(List<Product>), 200)]
    public async Task<ActionResult<List<Product>>> GetBatch([FromQuery] List<string> ids) {
        
        return Ok(await service.GetManyAsync(ids));
    }
    /// <summary>Создать товар.</summary>
    /// <remarks>Id создаёт MongoDB. Поля name и category обязательны. Цена и остаток неотрицательны. Пример тела доступен в Example Value.</remarks>
    /// <response code="201">Созданный товар. Заголовок Location содержит адрес GET этого товара.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Product), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 415)]
    public async Task<ActionResult<Product>> Create(ProductWriteRequest request) {
        var product = request.ToProduct();
        await service.AddAsync(product);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    /// <summary>Обновить все известные поля товара.</summary>
    /// <remarks>Передайте полный набор редактируемых полей. Пропущенные необязательные поля получают значения по умолчанию. Незнакомые приложению поля BSON сохраняются существующим репозиторием. Даже если значения не изменились, возвращается 204.</remarks>
    /// <param name="id">Id товара из GET или ответа POST.</param>
    /// <param name="request">Новые значения товара без id.</param>
    /// <response code="204">Товар обновлён; тело ответа отсутствует.</response>
    /// <response code="404">Товар не найден.</response>
    [HttpPut("{id}")]
    [Consumes("application/json")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 415)]
    public async Task<IActionResult> Update(string id, ProductWriteRequest request) =>
        await service.UpdateAsync(request.ToProduct(id)) ? NoContent() : Problem(statusCode: 404, title: "Товар не найден");

    /// <summary>Удалить товар.</summary>
    /// <param name="id">Id товара из GET или ответа POST.</param>
    /// <response code="204">Товар удалён; тело ответа отсутствует.</response>
    /// <response code="404">Товар не найден, в том числе при повторном удалении.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Delete(string id) =>
        await service.DeleteAsync(id) ? NoContent() : Problem(statusCode: 404, title: "Товар не найден");

    /// <summary>Получить статистику категорий.</summary>
    /// <remarks>Количество документов и средняя цена, без взвешивания по остатку. Сортировка по категории. В Student это задание TODO 6.</remarks>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(List<CategorySummary>), 200)]
    public async Task<ActionResult<List<CategorySummary>>> Statistics() => Ok(await service.GetStatisticsAsync());
    
    [HttpPost("fix-names")]
    public async Task<IActionResult> FixNames() {
        var db = HttpContext.RequestServices.GetRequiredService<IMongoDatabase>();
        var collection = db.GetCollection<BsonDocument>("products");

        var replacements = new Dictionary<string, string> {
            { "lfif", "Мышь" },
            { "lfiflfif", "Мышь беспроводная" },
            { "Мцувуышь", "Мышь игровая" },
            { "Мы. шь", "Мышь офисная" },
            { "here", "Товар" }
        };

        int updatedCount = 0;
        foreach (var pair in replacements) {
            var filter = Builders<BsonDocument>.Filter.Eq("name", pair.Key);
            var update = Builders<BsonDocument>.Update.Set("name", pair.Value);
            var result = await collection.UpdateManyAsync(filter, update);
            updatedCount += (int)result.ModifiedCount;
        }

        return Ok($"Исправлено документов: {updatedCount}");
    }
}
