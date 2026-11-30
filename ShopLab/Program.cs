using ShopLab.Api;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using ShopLab.Data;
using ShopLab.Repositories;
using ShopLab.Services;



// Имена полей в MongoDB: name, category, details... (C# сохраняет PascalCase).
ConventionRegistry.Register("camelCase", new ConventionPack { new CamelCaseElementNameConvention() }, _ => true);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages().AddMvcOptions(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

builder.Services.AddControllers(options => options.Filters.Add<ApiExceptionFilter>());

builder.Services.AddSwaggerGen(options => {
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopLab API", Version = "v1",
        Description = "Учебный каталог MongoDB. Те же данные, что в Razor Pages. Student сохраняет задания TODO и возвращает 501 для нереализованных операций. Для локального использования." });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "ShopLab.xml"), true);
    options.SchemaFilter<ExamplesFilter>();
    options.OperationFilter<ResponseExamplesFilter>();
});

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));

builder.Services.AddSingleton<IMongoClient>(sp => {
    var config = sp.GetRequiredService<IOptions<MongoSettings>>().Value;
    var settings = MongoClientSettings.FromConnectionString(config.ConnectionString);
    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
    return new MongoClient(settings);
});

builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>()
    .GetDatabase(sp.GetRequiredService<IOptions<MongoSettings>>().Value.Database));

builder.Services.AddScoped<IProductRepository, MongoProductRepository>();

builder.Services.AddScoped<ProductService>();

builder.Services.AddScoped<DemoDataSeeder>();

var app = builder.Build();

// Одинаковый разбор десятичных чисел на разных ОС; в форме используйте точку.
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en-US").AddSupportedCultures("en-US").AddSupportedUICultures("en-US"));

if (args.Contains("--seed") || args.Contains("--reset-demo")) {
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DemoDataSeeder>();
    if (args.Contains("--reset-demo")) {
        if (!args.Contains("--confirm=RESET")) {
            Console.Error.WriteLine("Сброс удалит товары учебной базы. Добавьте --confirm=RESET.");
            Environment.ExitCode = 2;
            return;
        }
        await seeder.ResetAsync();
        Console.WriteLine("Учебная коллекция восстановлена: 18 товаров.");
    } else Console.WriteLine(await seeder.SeedIfEmptyAsync());
    return;
}

app.UseSwagger();

app.UseSwaggerUI(options => {
    options.SwaggerEndpoint("v1/swagger.json", "ShopLab API v1");
    options.DocumentTitle = "ShopLab — Swagger UI";
});

app.MapControllers();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.MapGet("/", context => {
    context.Response.Redirect("/shop.html");
    return Task.CompletedTask;
});

app.Run();