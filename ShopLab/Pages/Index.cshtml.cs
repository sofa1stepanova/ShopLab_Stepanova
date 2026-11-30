using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ShopLab.Data;
using ShopLab.Models;
using ShopLab.Services;
namespace ShopLab.Pages;
public class IndexModel(ProductService service, DemoDataSeeder seeder, IOptions<MongoSettings> settings) : LabPageModel {
    [BindProperty(SupportsGet = true)] public ProductFilter Filter { get; set; } = new();
    public List<Product> Products { get; private set; } = [];
    public string DatabaseName => settings.Value.Database;
    public async Task OnGetAsync() {
        if (!ModelState.IsValid) { Error = "Проверьте фильтр: цена должна быть неотрицательным числом."; return; }
        try { Products = await service.SearchAsync(Filter); } catch(Exception ex) when(Handle(ex)) { }
    }
    public async Task<IActionResult> OnPostSeedAsync() {
        try { TempData["Message"] = await seeder.SeedIfEmptyAsync(); return RedirectToPage(); }
        catch(Exception ex) when(Handle(ex)) { return Page(); }
    }
}
