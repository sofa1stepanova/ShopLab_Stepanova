using Microsoft.AspNetCore.Mvc;
using ShopLab.Models;
using ShopLab.Services;
namespace ShopLab.Pages;
public class DeleteModel(ProductService service) : LabPageModel {
    [BindProperty(SupportsGet = true)] public string Id { get; set; } = "";
    public Product? Product { get; private set; }
    public async Task<IActionResult> OnGetAsync() {
        try { Product = await service.GetAsync(Id); if(Product is null) return NotFound(); }
        catch(Exception ex) when(Handle(ex)) { }
        return Page();
    }
    public async Task<IActionResult> OnPostAsync() {
        try { TempData["Message"] = await service.DeleteAsync(Id) ? "Товар удалён. Проверьте Compass." : "Товар уже был удалён."; return RedirectToPage("/Index"); }
        catch(Exception ex) when(Handle(ex)) { return Page(); }
    }
}
