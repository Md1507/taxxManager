using TaxManager.Data.Forecasting;
using TaxManager.Data.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace TaxManager.Data.Tests.Forecasting;

public sealed class ProfileNamesPersistenceTests
{
    [Fact]
    public async Task Clearing_a_name_stays_cleared_after_reopening()
    {
        using var db = new SqliteFileDatabase();
        Guid id;
        await using (var setup = db.Open())
        {
            await setup.Database.MigrateAsync();
            id = await new ForecastStore(setup).CreateAsync("{}");
        }
        await using (var edit = db.Open())
            await new ForecastStore(edit).RenameAsync(id, 0, "Tên cũ");
        await using (var edit = db.Open())
            await new ForecastStore(edit).RenameAsync(id, 1, "   ");
        await using var reopened = db.Open();
        Assert.Null((await new ForecastStore(reopened).ReadAsync(id))!.DisplayName);
    }

    [Fact]
    public async Task Rename_survives_reopening_without_changing_the_saved_input_or_revision()
    {
        using var db = new SqliteFileDatabase();
        Guid id;
        await using (var setup = db.Open())
        {
            await setup.Database.MigrateAsync();
            id = await new ForecastStore(setup).CreateAsync("{\"note\":\"giữ nguyên\"}");
        }
        await using (var edit = db.Open())
        {
            var store = new ForecastStore(edit);
            var document = await store.ReadAsync(id);
            await store.RenameAsync(id, document!.NameVersion, "  Hồ sơ gia đình  ");
        }
        await using var reopened = db.Open();
        var reader = new ForecastStore(reopened);
        var saved = await reader.ReadAsync(id);
        Assert.Equal("Hồ sơ gia đình", saved!.DisplayName);
        Assert.Equal("{\"note\":\"giữ nguyên\"}", saved.Payload);
        Assert.Equal(1, saved.Revision);
        Assert.Single(await reader.HistoryAsync(id));
    }
}
