using Microsoft.EntityFrameworkCore;
using TaxManager.Data.Forecasting;
using TaxManager.Data.Tests.CalculationHistory;
using TaxManager.Data.Tests.Fixtures;
using Xunit;

namespace TaxManager.Data.Tests.Forecasting;

public class ProfileNamesQueryTests
{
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
