using TaxManager.Data.Forecasting;
using TaxManager.Data.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TaxManager.Data.Protection;
using Xunit;

namespace TaxManager.Data.Tests.Forecasting;

public sealed class ProfileNamesPersistenceTests
{
    [Fact]
    public async Task Missing_name_ciphertext_is_not_silently_replaced_when_saving_input()
    {
        using var db = new SqliteFileDatabase();
        Guid id;
        await using (var setup = db.Open())
        {
            await setup.Database.MigrateAsync();
            id = await new ForecastStore(setup).CreateNamedAsync("{}", "Tên đã mã hóa");
            await setup.Database.ExecuteSqlInterpolatedAsync($"UPDATE ForecastDocuments SET DisplayNameEncrypted = NULL WHERE Id = {id}");
        }
        await using (var reader = db.Open())
        {
            await Assert.ThrowsAsync<DataProtectionException>(() => new ForecastStore(reader).ReadAsync(id));
        }
        await using (var writer = db.Open())
            await Assert.ThrowsAsync<DataProtectionException>(() => new ForecastStore(writer).UpdateAsync(id, 1, "{\"changed\":true}"));
    }

    [Fact]
    public async Task Default_numbers_survive_reopen_and_are_not_reused_after_deletion()
    {
        using var db = new SqliteFileDatabase();
        Guid first, second;
        await using (var context = db.Open())
        {
            await context.Database.MigrateAsync();
            var store = new ForecastStore(context);
            first = await store.CreateAsync("{}");
            second = await store.CreateAsync("{}");
        }
        await using (var context = db.Open())
        {
            var store = new ForecastStore(context);
            Assert.Equal(1, (await store.ReadAsync(first))!.DefaultNumber);
            Assert.Equal(2, (await store.ReadAsync(second))!.DefaultNumber);
            await store.DeleteAsync(first, 1);
        }
        await using (var context = db.Open())
        {
            var store = new ForecastStore(context);
            var third = await store.CreateAsync("{}");
            Assert.Equal(2, (await store.ReadAsync(second))!.DefaultNumber);
            Assert.Equal(3, (await store.ReadAsync(third))!.DefaultNumber);
        }
    }

    [Fact]
    public async Task Upgrade_assigns_distinct_numbers_to_existing_profiles_and_preserves_them()
    {
        using var db = new SqliteFileDatabase();
        Guid first, second;
        await using (var context = db.Open())
        {
            await context.Database.MigrateAsync();
            var store = new ForecastStore(context);
            first = await store.CreateAsync("{}");
            second = await store.CreateNamedAsync("{}", "Tên riêng");
            await context.GetService<IMigrator>().MigrateAsync("20261130122410_AddForecastNames");
        }
        await using (var context = db.Open())
        {
            context.ValidateProtection();
            await context.Database.MigrateAsync();
            var store = new ForecastStore(context);
            var one = await store.ReadAsync(first);
            var two = await store.ReadAsync(second);
            Assert.True(one!.DefaultNumber > 0);
            Assert.NotEqual(one.DefaultNumber, two!.DefaultNumber);
            Assert.Equal("Tên riêng", two.DisplayName);
            var number = one.DefaultNumber;
            await context.Database.MigrateAsync();
            Assert.Equal(number, (await store.ReadAsync(first))!.DefaultNumber);
        }
    }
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
