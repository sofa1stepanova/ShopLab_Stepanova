using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using ShopLab.Models;
namespace ShopLab.Api;

public class ExamplesFilter : ISchemaFilter {
    public static OpenApiObject ProductExample(bool withId) {
        var value = new OpenApiObject {
            ["name"] = new OpenApiString("Мышь"), ["category"] = new OpenApiString("Электроника"),
            ["price"] = new OpenApiDouble(1500), ["stock"] = new OpenApiInteger(12),
            ["tags"] = new OpenApiArray { new OpenApiString("usb"), new OpenApiString("sale") },
            ["details"] = new OpenApiObject { ["color"] = new OpenApiString("Чёрный"), ["material"] = new OpenApiString("Пластик") }
        };
        if (withId) value["id"] = new OpenApiString("507f1f77bcf86cd799439011");
        return value;
    }
    public void Apply(OpenApiSchema schema, SchemaFilterContext context) {
        if (context.Type == typeof(ProductWriteRequest)) schema.Example = ProductExample(false);
        if (context.Type == typeof(Product)) schema.Example = ProductExample(true);
        if (context.Type == typeof(ProductDetails)) schema.Example = new OpenApiObject {
            ["color"] = new OpenApiString("Чёрный"), ["material"] = new OpenApiString("Пластик")
        };
        if (context.Type == typeof(CategorySummary)) schema.Example = new OpenApiObject {
            ["category"] = new OpenApiString("Электроника"), ["count"] = new OpenApiInteger(1), ["averagePrice"] = new OpenApiDouble(1500)
        };
    }
}

public class ResponseExamplesFilter : IOperationFilter {
    public void Apply(OpenApiOperation operation, OperationFilterContext context) {
        foreach (var (code, response) in operation.Responses) {
            if (int.TryParse(code, out var errorStatus) && errorStatus >= 400) {
                var errorMedia = response.Content.Values.FirstOrDefault();
                if (errorMedia is not null) {
                    response.Content.Clear();
                    response.Content["application/problem+json"] = errorMedia;
                }
            }
            foreach (var media in response.Content.Values) {
                if (code == "200" || code == "201") {
                    media.Example = context.MethodInfo.Name switch {
                        "Search" => new OpenApiArray { ExamplesFilter.ProductExample(true) },
                        "Statistics" => new OpenApiArray { new OpenApiObject {
                            ["category"] = new OpenApiString("Электроника"), ["count"] = new OpenApiInteger(1), ["averagePrice"] = new OpenApiDouble(1500) } },
                        _ => ExamplesFilter.ProductExample(true)
                    };
                } else if (int.TryParse(code, out var status) && status >= 400) {
                    var example = new OpenApiObject { ["status"] = new OpenApiInteger(status),
                        ["title"] = new OpenApiString(status switch { 400 => "Ошибка проверки данных", 404 => "Товар не найден", 501 => "Учебное задание ещё не выполнено", 503 => "MongoDB недоступна", 415 => "Unsupported Media Type", _ => "Внутренняя ошибка API" }) };
                    if (status == 400) example["errors"] = new OpenApiObject { ["request"] = new OpenApiArray { new OpenApiString("Неверный идентификатор товара.") } };
                    media.Example = example;
                }
            }
        }
        foreach (var parameter in operation.Parameters) {
            parameter.Example = parameter.Name.ToLowerInvariant() switch {
                "id" => new OpenApiString("507f1f77bcf86cd799439011"),
                "category" => new OpenApiString("Электроника"), "maxprice" => new OpenApiDouble(2000),
                "instockonly" => new OpenApiBoolean(true), "tag" => new OpenApiString("usb"),
                "color" => new OpenApiString("Чёрный"), _ => parameter.Example
            };
        }
    }
}
