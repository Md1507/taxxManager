using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace TaxManager.Web.Accounts;

// Explicit additive upgrade for the separate synthetic registry, originally created without migrations.
// Tax DB migrations and encrypted data never pass through this initializer.
public static class LocalIdentitySchema
{
    public static void Initialize(LocalIdentityDb db, bool existing)
    {
        db.Database.OpenConnection();
        try
        {
            var connection = db.Database.GetDbConnection();
            var tables = Read(connection, "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'");
            if (tables.Count == 0)
            {
                if (existing) throw new InvalidDataException("Existing account registry is empty; it will not be recreated.");
                db.Database.EnsureCreated(); // Only a genuinely new, empty registry.
                db.Database.ExecuteSqlRaw("PRAGMA user_version=1");
                return;
            }
            using var transaction = connection.BeginTransaction();
            var version = Read(connection, "PRAGMA user_version", transaction).Single();
            if (version is not ("0" or "1")) throw new InvalidDataException("Unsupported account registry version.");
            foreach (var table in new[] { "AspNetUsers", "AspNetRoles", "AspNetRoleClaims", "AspNetUserClaims", "AspNetUserLogins", "AspNetUserRoles", "AspNetUserTokens" })
                if (!tables.Contains(table)) throw new InvalidDataException("Account registry is incomplete; it will not be recreated.");
            if (!Read(connection, "SELECT name FROM pragma_table_info('AspNetUsers')", transaction).Contains("StoreRoot"))
                throw new InvalidDataException("Account registry is not a local synthetic registry.");
            if (version == "0")
            {
                if (tables.Contains("AspNetUserPasskeys")) throw new InvalidDataException("Unversioned passkey table requires review.");
                Execute(connection, """
                    CREATE TABLE "AspNetUserPasskeys" (
                        "CredentialId" BLOB NOT NULL CONSTRAINT "PK_AspNetUserPasskeys" PRIMARY KEY,
                        "UserId" TEXT NOT NULL,
                        "Data" TEXT NOT NULL,
                        CONSTRAINT "FK_AspNetUserPasskeys_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
                    );
                    CREATE INDEX "IX_AspNetUserPasskeys_UserId" ON "AspNetUserPasskeys" ("UserId");
                    PRAGMA user_version=1;
                    """, transaction);
            }
            if (!Read(connection, "SELECT name FROM pragma_table_info('AspNetUserPasskeys')", transaction)
                .SetEquals(["CredentialId", "UserId", "Data"]) ||
                !Read(connection, "SELECT name || ':' || type || ':' || [notnull] || ':' || pk FROM pragma_table_info('AspNetUserPasskeys')", transaction)
                    .SetEquals(["CredentialId:BLOB:1:1", "UserId:TEXT:1:0", "Data:TEXT:1:0"]) ||
                !Read(connection, "SELECT [table] || ':' || [from] || ':' || [to] || ':' || on_delete FROM pragma_foreign_key_list('AspNetUserPasskeys')", transaction)
                    .SetEquals(["AspNetUsers:UserId:Id:CASCADE"]) ||
                Read(connection, "PRAGMA foreign_key_check", transaction).Count != 0)
                throw new InvalidDataException("Invalid account registry schema or references.");
            transaction.Commit();
        }
        finally { db.Database.CloseConnection(); }
    }
    private static HashSet<string> Read(DbConnection connection, string sql, DbTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        var values = new HashSet<string>(StringComparer.Ordinal);
        while (reader.Read()) values.Add(Convert.ToString(reader.GetValue(0), System.Globalization.CultureInfo.InvariantCulture)!);
        return values;
    }
    private static void Execute(DbConnection connection, string sql, DbTransaction transaction)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
