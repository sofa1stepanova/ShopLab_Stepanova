using Microsoft.AspNetCore.Mvc;
using ShopLab.Services;
namespace ShopLab.Pages;
public class DocumentModel(ProductService service) : LabPageModel {
    public string Json { get; private set; } = "";
    public async Task<IActionResult> OnGetAsync(string id) {
        try { var json = await service.GetJsonAsync(id); if(json is null) return NotFound(); Json = json; }
        catch(Exception ex) when(Handle(ex)) { }
        return Page();
    }
}
