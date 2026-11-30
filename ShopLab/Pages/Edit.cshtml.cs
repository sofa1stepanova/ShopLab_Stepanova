using Microsoft.AspNetCore.Mvc;
using ShopLab.Models;
using ShopLab.Services;
namespace ShopLab.Pages;
public class EditModel(ProductService service) : LabPageModel {
    [BindProperty] public Product Input { get; set; } = new();
    [BindProperty] public string? TagsText { get; set; }
    public bool IsEdit => Input.Id is not null;
    public async Task<IActionResult> OnGetAsync(string? id) {
        if(id is null) return Page();
        try {
            var product = await service.GetAsync(id);
            if(product is null) return NotFound();
            Input = product; TagsText = string.Join(", ", product.Tags);
        } catch(Exception ex) when(Handle(ex)) { }
        return Page();
    }
    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) return Page();
        Input.Tags = (TagsText ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        try {
            if(IsEdit) {
                if(!await service.UpdateAsync(Input)) { Error = "Товар уже удалён. Вернитесь в каталог."; return Page(); }
            } else await service.AddAsync(Input);
            TempData["Message"] = $"Сохранено в MongoDB. _id: {Input.Id}. Обновите Compass.";
            return RedirectToPage("/Index");
        } catch(Exception ex) when(Handle(ex)) { return Page(); }
    }
}
