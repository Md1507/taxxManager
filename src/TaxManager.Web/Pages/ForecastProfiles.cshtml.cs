using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaxManager.Data.Forecasting;
using TaxManager.Data.Audit;
using TaxManager.Data.Protection;

namespace TaxManager.Web.Pages;

public sealed class ForecastProfilesModel(TaxManager.Web.Backup.SelectedDatabase database) : PageModel
{
    public sealed record ProfileRow(Guid Id, int Revision, bool IsComplete, string Name, string? CustomName, int NameVersion, DateTimeOffset? UpdatedAt);
    public IReadOnlyList<ProfileRow> Profiles { get; private set; } = [];
    [BindProperty] public Guid Id { get; set; }
    [BindProperty] public int NameVersion { get; set; }
    [BindProperty] public string? ProfileName { get; set; }
    public bool Renaming { get; private set; }
    public bool RenameInline { get; private set; }

    private static string Label(ForecastDocument d) => !string.IsNullOrEmpty(d.DisplayName) ? d.DisplayName :
        $"Hồ sơ thuế {d.DefaultNumber}";

    public async Task<IActionResult> OnGetAsync(Guid? rename)
    {
        try
        {
            await using var context = database.Open();
            var store = new ForecastStore(context);
            if (rename is not null)
            {
                var document = await store.ReadAsync(rename.Value);
                if (document is null) return NotFound();
                Id = document.Id; NameVersion = document.NameVersion; ProfileName = document.DisplayName;
                Renaming = true;
            }
            else
            {
                await LoadProfilesAsync(store);
            }
        }
        catch (Exception ex) when (ex is DataProtectionException or JsonException or DbUpdateException or Microsoft.Data.Sqlite.SqliteException
            or ArgumentException or InvalidOperationException or KeyNotFoundException)
        { ModelState.AddModelError(string.Empty, "Không thể mở hồ sơ: kiểm tra khóa bảo vệ và dữ liệu."); }
        return Page();
    }

    public async Task<IActionResult> OnPostRenameAsync()
    {
        Renaming = true;
        if (ProfileName is { } name && StringInfo.ParseCombiningCharacters(name.Trim()).Length > 100)
            ModelState.AddModelError(nameof(ProfileName), "Tên hồ sơ tối đa 100 ký tự.");
        if (!ModelState.IsValid) return await RenameErrorAsync();
        try
        {
            await using var context = database.Open();
            await new ForecastStore(context).RenameAsync(Id, NameVersion, ProfileName);
            return RedirectToPage();
        }
        catch (Exception ex) when (ex is DataProtectionException or DbUpdateException or InvalidOperationException or Microsoft.Data.Sqlite.SqliteException)
        {
            // Keep the summary actionable when the optimistic concurrency check fails.
            // The dialog renders the ProfileName field, so the error must target that
            // field rather than an empty summary entry.
            ModelState.AddModelError(nameof(ProfileName), "Không thể đổi tên. Hồ sơ có thể đã thay đổi hoặc đã bị xóa. Hãy mở lại và kiểm tra.");
            return await RenameErrorAsync();
        }
    }

    private async Task LoadProfilesAsync(ForecastStore store)
    {
        var documents = await store.ListAsync();
        var updated = documents.Count == 0 ? new Dictionary<Guid, DateTimeOffset>() : await store.ReadUpdatedDatesAsync();
        Profiles = documents.Select(d => new ProfileRow(d.Id, d.Revision, ForecastModel.HasCompleteInputs(d), Label(d), d.DisplayName, d.NameVersion,
            updated.TryGetValue(d.Id, out var date) ? date : d.NameUpdatedAtUtc)).ToArray();
    }

    private async Task<IActionResult> RenameErrorAsync()
    {
        try
        {
            await using var context = database.Open();
            await LoadProfilesAsync(new ForecastStore(context));
            RenameInline = Profiles.Any(p => p.Id == Id);
        }
        catch (Exception ex) when (ex is DataProtectionException or JsonException or DbUpdateException or Microsoft.Data.Sqlite.SqliteException
            or ArgumentException or InvalidOperationException or KeyNotFoundException) { }
        return Page();
    }
}
