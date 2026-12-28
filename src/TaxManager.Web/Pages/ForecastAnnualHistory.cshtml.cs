using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaxManager.Data.Forecasting;
using TaxManager.Data.Protection;

namespace TaxManager.Web.Pages;

public sealed class ForecastAnnualHistoryModel(TaxManager.Web.Backup.SelectedDatabase database) : PageModel
{
    public Guid Id { get; private set; }
    public bool ProfileExists { get; private set; }
    public AnnualCalculationSnapshot? Selected { get; private set; }
    public IReadOnlyList<AnnualCalculationSnapshot> History { get; private set; } = [];
    public async Task<IActionResult> OnGetAsync(Guid id, Guid? record)
    {
        Id = id;
        await using var context = database.Open();
        var service = new AnnualForecastService(context);
        try
        {
            ProfileExists = await new ForecastStore(context).ReadAsync(id) is not null;
            History = await service.HistoryAsync(id);
        }
        catch (DataProtectionException)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
        if (!ProfileExists && History.Count == 0) return NotFound();
        if (record is not null)
        {
            Selected = await service.ReadAsync(id, record.Value);
            if (Selected is null) return NotFound();
        }
        return Page();
    }
}
