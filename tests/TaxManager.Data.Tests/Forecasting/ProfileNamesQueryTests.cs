using Microsoft.EntityFrameworkCore;
using TaxManager.Data.Forecasting;
using TaxManager.Data.Protection;
using TaxManager.Data.Tests.CalculationHistory;
using TaxManager.Data.Tests.Fixtures;
using Xunit;

namespace TaxManager.Data.Tests.Forecasting;

public class ProfileNamesQueryTests
{
    [Fact]
    public async Task Updated_dates_exclude_deleted_profiles_but_preserve_their_audit()
    {
        using var db = new SqliteFileDatabase();
        Guid activeId, deletedId;
        await using (var writer = db.Open())
        {
            await writer.Database.MigrateAsync();
            var store = new ForecastStore(writer);
            activeId = await store.CreateNamedAsync("{}", "Còn lại");
            deletedId = await store.CreateNamedAsync("{}", "Đã xóa");
            await store.DeleteAsync(deletedId, 1);
        }
        await using var reader = db.Open();
        var recorder = new HistoryCommandRecorder();
        await using var measured = db.Open(recorder);
        var dates = await new ForecastStore(measured).ReadUpdatedDatesAsync();
        Assert.Single(dates);
        Assert.Contains(activeId, dates.Keys);
        Assert.DoesNotContain(deletedId, dates.Keys);
        Assert.Equal(1, recorder.Commands.Count(s => s.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)));
        Assert.True(await reader.Set<TaxManager.Data.Audit.AuditEvent>().AnyAsync(x => x.ProfileId == deletedId));
    }

    [Fact]
    public async Task Updated_dates_authenticate_the_latest_event_without_reading_older_payloads()
    {
        using var db = new SqliteFileDatabase();
        Guid id;
        await using (var writer = db.Open())
        {
            await writer.Database.MigrateAsync();
            var store = new ForecastStore(writer);
            id = await store.CreateNamedAsync("{}", "Tên ban đầu");
            await store.RenameAsync(id, 1, "Tên mới");
            await writer.Database.ExecuteSqlInterpolatedAsync($"UPDATE AuditEvents SET Payload = X'00' WHERE ProfileId = {id} AND Entity = 'ForecastDocument' AND Action = 'Add'");
        }
        await using (var reader = db.Open())
        {
            var dates = await new ForecastStore(reader).ReadUpdatedDatesAsync();
            Assert.True(dates.ContainsKey(id));
        }
        await using (var corrupt = db.Open())
            await corrupt.Database.ExecuteSqlInterpolatedAsync($"UPDATE AuditEvents SET Payload = X'00' WHERE ProfileId = {id} AND Entity = 'ForecastDocument' AND Action = 'Update'");
        await using var reopened = db.Open();
        await Assert.ThrowsAsync<DataProtectionException>(() => new ForecastStore(reopened).ReadUpdatedDatesAsync());
    }

    [Fact]
    public async Task UpdatedDatesAddOnlyOneQueryRegardlessOfAuditCount()
    {
        using var db = new SqliteFileDatabase();
        await using (var writer = db.Open())
        {
            await writer.Database.MigrateAsync();
            var store = new ForecastStore(writer);
            for (var i = 0; i < 4; i++)
            {
                var id = await store.CreateNamedAsync("{}", "Tên " + i);
                await store.RenameAsync(id, 1, "Tên mới " + i);
                if (i == 0) await AssertQueryCount(db, 1);
            }
        }
        await AssertQueryCount(db, 4);
    }

    private static async Task AssertQueryCount(SqliteFileDatabase db, int expectedProfiles)
    {
        var recorder = new HistoryCommandRecorder();
        await using var reader = db.Open(recorder);
        var dates = await new ForecastStore(reader).ReadUpdatedDatesAsync();
        Assert.Equal(expectedProfiles, dates.Count);
        Assert.Equal(1, recorder.Commands.Count(s => s.StartsWith("SELECT", StringComparison.OrdinalIgnoreCase)));
    }
}
