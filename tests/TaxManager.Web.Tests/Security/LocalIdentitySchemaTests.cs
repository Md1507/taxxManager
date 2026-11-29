using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaxManager.Web.Accounts;
using TaxManager.Web.Demo;
using Xunit;
using static TaxManager.Web.Tests.Security.PasskeyHttpTests;

namespace TaxManager.Web.Tests.Security;

public sealed class LocalIdentitySchemaTests
{
    [Fact]
    public async Task Populated_legacy_registry_upgrades_additively_and_second_start_preserves_all_old_rows()
    {
        string root;
        LocalUser user;
        await using (var host = await Host())
        {
            root = host.Services.GetRequiredService<SyntheticDatabase>().RootPath;
            user = await Account(host);
            using var client = Client(host);
            await SignIn(client);
            await BackupCodesHttpTests.Generate(client);
        }
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Path.Combine(root, "accounts", "identity.db"), Pooling = false, ForeignKeys = true }.ToString());
        await connection.OpenAsync();
        await Execute(connection, "DROP TABLE AspNetUserPasskeys; PRAGMA user_version=0;");
        var before = await Snapshot(connection);
        await connection.CloseAsync();
        for (var iteration = 0; iteration < 2; iteration++)
        {
            await using var reopened = await Host(root);
            using var reader = Client(reopened);
            await SignIn(reader);
            using var scope = reopened.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<LocalUser>>();
            var same = (await users.FindByIdAsync(user.Id))!;
            Assert.Equal(user.StoreRoot, same.StoreRoot);
            Assert.Equal(10, await scope.ServiceProvider.GetRequiredService<BackupCodes>().CountAsync(same));
            await connection.OpenAsync();
            Assert.Equal(before, await Snapshot(connection));
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA user_version";
            Assert.Equal(1L, await command.ExecuteScalarAsync());
            await connection.CloseAsync();
        }
    }

    [Theory]
    [InlineData("DROP TABLE AspNetUserClaims")]
    [InlineData("PRAGMA user_version=2")]
    [InlineData("DROP TABLE AspNetUserPasskeys; CREATE TABLE AspNetUserPasskeys (CredentialId BLOB PRIMARY KEY, UserId TEXT, Data TEXT)")]
    public async Task Incomplete_future_or_malformed_registry_is_rejected_without_recreation(string corruption)
    {
        string root;
        await using (var host = await Host()) { root = host.Services.GetRequiredService<SyntheticDatabase>().RootPath; await Account(host); }
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Path.Combine(root, "accounts", "identity.db"), Pooling = false }.ToString());
        await connection.OpenAsync();
        await Execute(connection, corruption);
        var before = await Snapshot(connection);
        await connection.CloseAsync();
        await Assert.ThrowsAsync<InvalidDataException>(() => Host(root));
        await connection.OpenAsync();
        Assert.Equal(before, await Snapshot(connection));
    }
    private static async Task<string> Snapshot(SqliteConnection connection)
    {
        var tables = new Dictionary<string, List<object[]>>();
        foreach (var table in new[] { "AspNetUsers", "AspNetRoles", "AspNetUserClaims", "AspNetRoleClaims", "AspNetUserRoles", "AspNetUserTokens", "AspNetUserLogins" })
        {
            using var exists = connection.CreateCommand();
            exists.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name=$table";
            exists.Parameters.AddWithValue("$table", table);
            if ((long)(await exists.ExecuteScalarAsync())! == 0) continue;
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM " + table + " ORDER BY rowid"; // Closed table allowlist above.
            using var reader = await command.ExecuteReaderAsync();
            var rows = new List<object[]>();
            while (await reader.ReadAsync()) { var row = new object[reader.FieldCount]; reader.GetValues(row); rows.Add(row); }
            tables[table] = rows;
        }
        return JsonSerializer.Serialize(tables);
    }
    private static async Task Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand(); command.CommandText = sql; await command.ExecuteNonQueryAsync();
    }
}
