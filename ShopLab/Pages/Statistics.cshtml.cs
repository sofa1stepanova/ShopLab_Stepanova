using ShopLab.Models;
using ShopLab.Services;
namespace ShopLab.Pages;
public class StatisticsModel(ProductService service) : LabPageModel {
    public List<CategorySummary> Rows { get; private set; } = [];
    public async Task OnGetAsync() {
        try { Rows = await service.GetStatisticsAsync(); }
        catch(Exception ex) when(Handle(ex)) { }
    }
}
