using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxManager.Data.Migrations;

public partial class AddForecastDefaultNumbers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(name: "DefaultNumber", table: "ForecastDocuments", type: "INTEGER", nullable: false, defaultValue: 0L);
        migrationBuilder.Sql("""
            CREATE TABLE ForecastProfileNumbers (Number INTEGER PRIMARY KEY AUTOINCREMENT, DocumentId TEXT NOT NULL UNIQUE);
            INSERT INTO ForecastProfileNumbers (DocumentId) SELECT Id FROM ForecastDocuments ORDER BY Id;
            UPDATE ForecastDocuments SET DefaultNumber = (SELECT Number FROM ForecastProfileNumbers WHERE DocumentId = ForecastDocuments.Id);
            CREATE TRIGGER AssignForecastProfileNumber AFTER INSERT ON ForecastDocuments
            BEGIN
                INSERT INTO ForecastProfileNumbers (DocumentId) VALUES (NEW.Id);
                UPDATE ForecastDocuments SET DefaultNumber = last_insert_rowid() WHERE Id = NEW.Id;
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TRIGGER AssignForecastProfileNumber; DROP TABLE ForecastProfileNumbers;");
        migrationBuilder.DropColumn(name: "DefaultNumber", table: "ForecastDocuments");
    }
}
